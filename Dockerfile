# Builds and publishes the Api project plus the Wasm client, then serves both from a single
# runtime image: the Wasm build's wwwroot is copied into the Api's wwwroot so the API and the
# browser client ship as one container, with no CORS needed in production. See docker-compose.yml
# for how this image is meant to be run.
#
# Only Src/Api and Src/Wasm are targeted explicitly below (never the .slnx) so Src/Mobile's MAUI
# workloads (Android/iOS/MacCatalyst), which aren't installed in this image, are never touched.

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY . .

RUN dotnet publish Src/Api/Api.csproj -c Release -o /app/api
RUN dotnet publish Src/Wasm/Wasm.csproj -c Release -o /app/wasm

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/api .
COPY --from=build /app/wasm/wwwroot ./wwwroot

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Api.dll"]
