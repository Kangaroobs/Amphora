using Client;
using Client.Auth;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using UI;
using Wasm;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<Routes>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// When Wasm runs standalone (its own dev-server launch profile, separate from the Api's), same-origin
// calls would hit the Wasm dev server instead of the Api. wwwroot/appsettings.Development.json sets
// ApiBaseAddress to point at the Api explicitly; when absent (e.g. published into the Api's own
// wwwroot per CLAUDE.md), same-origin is correct and this falls back to the host's own address.
var apiBaseAddress = builder.Configuration["ApiBaseAddress"] is { } configuredApiBaseAddress
    ? new Uri(configuredApiBaseAddress)
    : new Uri(builder.HostEnvironment.BaseAddress);

builder.Services.AddScoped<ITokenStore, BrowserLocalStorageTokenStore>();
builder.Services.AddHttpDispatcher(apiBaseAddress);
builder.Services.AddUI();

await builder.Build().RunAsync();