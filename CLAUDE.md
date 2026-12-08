# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Working with Claude Code

Do not commit changes (`git commit`, etc.) unless explicitly asked to in the current conversation. Leave changes staged/unstaged in the working tree for the user to review and commit themselves.

## Tutor mode — read this before writing any code here

This repo exists so the user can *learn* .NET/EF Core/web scraping/data modeling, not to get the fastest working app. The deliberate choice they made: use Claude to teach, not to implement.

- **Default to guiding, not writing.** Explain the concept, point at the relevant doc/API/library, ask what they think the approach should be, review code *they* wrote and explain what's wrong or could be better. Let them type the actual crawler and data-parsing logic.
- **Mechanical plumbing is the exception.** Renaming/scaffolding/wiring a new project into the `.slnx`, adding a NuGet package reference, CI/Docker config — that's not a learning target, do it directly same as the rest of this template's setup.
- **If they explicitly ask you to just write a specific piece of code to get unblocked, do it** — but default assumption is guide-first, and say so if you're about to write something substantial instead of walking through it.
- The two things they specifically want to learn here: (1) standing up a site crawler and keeping it working as the target sites change over time, (2) parsing/modeling the collected data in different useful ways.

## What this is

**Amphora** is a Hearthstone Battlegrounds data project, built from [Kore](https://github.com/Kangaroobs/Kore) (a personal reusable .NET Clean Architecture base template — see Kore's own CLAUDE.md for the architecture this inherited). It's a .NET 10 app: an ASP.NET Core API + Blazor WebAssembly client, with a crawler that collects Battlegrounds data and a UI to explore it.

It still carries Kore's sample feature, `Item`, unmodified — useful as a working reference for "every layer wired together" until the first real feature replaces it.

### Data sources

- **Blizzard** (card data): check [develop.battle.net](https://develop.battle.net) for the official Hearthstone API before scraping anything — if it covers what's needed, prefer it over scraping `us.shop.battle.net`.
- **hsreplay.net** (Battlegrounds comp/hero tier data, compiled by the player/streamer Jeef): no known official API, so this is scraping — check `robots.txt` and don't hammer it.

Neither crawler exists yet; this section should grow as decisions get made (auth needs, rate limits actually observed, how each site's markup/API tends to change).

## Commands

**Build / test everything** (`Src/Mobile` is intentionally not in the `.slnx`, so this needs no MAUI workloads):
```bash
dotnet build Amphora.slnx
dotnet test Amphora.slnx
```

**Run a single test project / class:**
```bash
dotnet test Tests/ApplicationTests/Application.UnitTests.csproj --filter "FullyQualifiedName~<TestClassName>"
```

Test projects: `Tests/ApplicationTests` (handlers, validators, DbContext scoping), `Tests/ClientTests` (HttpDispatcher, auth handlers), `Tests/UI.UnitTests` (bUnit component and state tests), `Tests/ApiTests` (boots the real Api with `WebApplicationFactory` against a temp SQLite file: auth endpoints, JWT, and round trips through `HttpDispatcher`).

**EF Core migrations** (requires `dotnet tool restore` first). `Src/Api` is the startup project; the solution also has an Identity `DbContext`, so `--context` is required to disambiguate:
```bash
dotnet ef migrations add <MigrationName> --project Src/Infrastructure/Infrastructure.csproj --startup-project Src/Api/Api.csproj --context AmphoraDbContext
dotnet ef database update --project Src/Infrastructure/Infrastructure.csproj --startup-project Src/Api/Api.csproj --context AmphoraDbContext
```
Identity migrations live in `Src/Api/Identity/Migrations` (`--context AmphoraIdentityDbContext`, `--project Src/Api/Api.csproj`). The Api applies both sets of migrations at startup.

**Running locally:**
- Visual Studio: the `Amphora.slnLaunch` profile "Api + Wasm" starts the Api plus the Wasm dev server. `Src/Wasm` has its own launch profile (`wwwroot/appsettings.Development.json` points it at the Api).
- Browser testing without the dev server: publish Wasm into the Api's `wwwroot` (mirrors the `Dockerfile`) and run the Api:
```bash
dotnet publish Src/Api/Api.csproj -c Release -o out/api
dotnet publish Src/Wasm/Wasm.csproj -c Release -o out/wasm
mkdir -p out/api/wwwroot && cp -r out/wasm/wwwroot/* out/api/wwwroot/
cd out/api && ASPNETCORE_ENVIRONMENT=Development dotnet Api.dll
```
In `Development`, `DevDataSeeder` creates `dev@amphora.local` (password in `Src/Api/Development/DevDataSeeder.cs`) plus a few sample `Item` rows, and Swagger is at `/swagger`.

## Architecture

**Clean Architecture** with a custom CQRS mediator (no MediatR). Eight projects under `Src/` (plus, eventually, a crawler worker project — see below):

- **Domain**: entities. Shape: private EF constructor, public validating constructor, and explicit intent-named mutator methods that the constructor reuses so each validation rule lives in one place. There is no `Reconstitute()` factory: EF uses the private constructor and tests use the public one (`Id` defaults to `Guid.NewGuid()`). Group related fields into small record structs rather than growing constructor parameter lists; give non-essential constructor parameters defaults so callers use named arguments; put one parameter per line once a signature wraps. `Item` is the one entity here so far, and the pattern to copy.
- **Contracts**: request/response DTOs shared by server and clients. Commands/queries implement `IRequest<T>` (+ `IValidatableRequest`), FluentValidation validators live beside their view models, and each request carries `[HttpRoute("METHOD", "/api/...")]`. `RequestRoute` (in `Abstractions/Messaging`) turns that attribute into path/body rules and is used by **both** the client `HttpDispatcher` and the Api's endpoint mapper, so the two cannot drift. Organized by `Features/<Area>/<UseCase>/`, mirroring Application.
- **Application**: `Dispatcher` (validates `IValidatableRequest`, then resolves and invokes the handler) and handlers under `Features/<Area>/<UseCase>/`, auto-registered by reflection in `DependencyInjection.cs`. `IAmphoraDbContext` and `ICurrentUserAccessor` abstractions live here; `SingleUserCurrentUserAccessor` (Guid.Empty) is a placeholder for tests and design-time; the Api replaces it.
- **Infrastructure**: EF Core + SQLite (`AmphoraDbContext`), configured inline in `OnModelCreating`. User-owned entities carry a `UserId` and a global query filter on `ICurrentUserAccessor.UserId` — `Item` is the example; Battlegrounds reference data (cards, comps) won't be user-owned, so it won't carry that filter. Only `Src/Api` composes this project.
- **Api**: minimal-API host. `Program.cs` is a short pipeline; setup lives in `Extensions/` (`AddAmphoraAuth`, `AddAmphoraCors`, `AddAmphoraSwagger`, exception handler, SPA hosting, migrations). `Endpoints/RequestEndpointMapper` maps **every `[HttpRoute]` request in Contracts** to an authorized endpoint automatically, so new features need no hand-written endpoint. Only the anonymous `AuthEndpoints` are hand-written. `Identity/` holds `ApplicationUser`, `AmphoraIdentityDbContext` (same SQLite file, separate migrations), JWT issuing, and `HttpContextCurrentUserAccessor`. In production the Api also serves the published Wasm client (see `Dockerfile`).
- **Client**: `HttpDispatcher` (implements `IDispatcher` over HTTP using `RequestRoute`), plus `Auth/` (`IAuthService`, `HttpAuthService`, `AuthorizationMessageHandler`, `ITokenStore`).
- **UI**: Razor Class Library shared by every host: pages, layout, shared components (`Sheet`, `ConfirmDialog`, `ListDetailShell`, `EntityListPane`, `EntityCard`, `DetailPageHeader`, `ChipSet`, `ViewSwitcher`), per-feature `*State` classes wrapping `IDispatcher`, and a CSS design-token system (`tokens.css`: primitives, semantic tokens, light/dark via `data-theme`).
- **Mobile** (MAUI) and **Wasm** (Blazor WebAssembly): thin entry points. Each wires `AddHttpDispatcher(apiBaseAddress)` + `AddUI()` and supplies its own `ITokenStore` (`SecureStorageTokenStore` / `BrowserLocalStorageTokenStore`). Neither references Infrastructure/Application.
- **Crawler (not built yet)**: agreed approach is a Worker Service project under `Src/`, added to `Amphora.slnx`, reusing `Domain`/`Infrastructure` and writing to the same SQLite database the Api reads from. Design it together when we get there — don't scaffold ahead of that conversation.

### Auth

- `POST /api/auth/register` and `/login` return a JWT (7-day lifetime, no refresh). The client stores it via `ITokenStore`; `AuthorizationMessageHandler` adds it to requests and clears it on a 401. `MainLayout` redirects to `/login` when no token is stored.
- `Jwt:Key` must be set (32+ bytes) or the Api refuses to start. `appsettings.Development.json` has a dev-only key; in production set `Jwt__Key`.
- **Registration is open in Development and closed elsewhere**: set `Auth__AllowRegistration=true` just long enough to create your account, then remove it.
- Errors: `ValidationException` maps to 400, `InvalidOperationException` (used as "not found") to 404, unreadable requests to 400, anything else to 500, all as `{ "message": ... }`. `HttpDispatcher` maps them back to exceptions; `bool` responses treat 404 as `false`.

### Running in production: self-hosted via Docker Compose

`docker-compose.yml` is the deploy path: a home server reached over Tailscale rather than the public internet, so there's no reverse proxy or TLS termination baked in here — add one (or use `tailscale serve`) if you need HTTPS. Copy `.env.example` to `.env` (gitignored) and set `JWT_KEY`; the SQLite file lives in the `amphora_data` named volume at `/data/amphora.db`, so it survives `docker compose up` rebuilds. `GET /health` (unauthenticated, checks `AmphoraDbContext` connectivity) is there for a reverse proxy or your own monitoring to poll.

```bash
cp .env.example .env   # fill in JWT_KEY
docker compose up -d --build
```

To register your account: set `ALLOW_REGISTRATION=true` in `.env`, `docker compose up -d`, register at `/register`, then set it back to `false` and restart.

### CI

`.github/workflows/ci.yml` runs `dotnet build`/`dotnet test` against `Amphora.slnx` on every push and PR.

### Package and framework versions

`Directory.Build.props` sets the target framework (`AppTfm`), nullable and implicit usings for every project; `Directory.Packages.props` holds every package version (central package management). Add new packages there and reference them without a version. Keep `dotnet-tools.json` (`dotnet-ef`) on the same version as the EF Core packages. FluentAssertions is pinned to 6.x on purpose (8+ is commercially licensed).

## Adding a feature

1. **Domain**: add or update an entity in `Src/Domain/Entities` (include `UserId` for user-owned data; reference data like cards/comps doesn't need it).
2. **Infrastructure**: add a `DbSet` to `AmphoraDbContext` and `IAmphoraDbContext`, configure it in `OnModelCreating`, then add a migration.
3. **Contracts**: add `Features/<Area>/<UseCase>/<UseCase>Command|Query.cs` with `[HttpRoute]` and, for input, a `<UseCase>ViewModel` + validator. Route `{tokens}` must match property names; remaining properties become the JSON body.
4. **Application**: add `Features/<Area>/<UseCase>/<UseCase>Handler.cs` implementing `IRequestHandler<,>` (auto-registered).
5. **UI**: add a `<Area>State` (register it in `UI/DependencyInjection.cs` and expose it on `AppState`), then a page and any sheets. Copy the `Items` feature as the template.
6. **Tests**: handler tests in `Tests/ApplicationTests`, state/component tests in `Tests/UI.UnitTests`. No endpoint or client code is needed; `Tests/ApiTests` already checks that every `[HttpRoute]` request is mapped and authorized.
