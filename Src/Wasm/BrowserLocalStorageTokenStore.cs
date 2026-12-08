using Client.Auth;
using Microsoft.JSInterop;

namespace Wasm;

public sealed class BrowserLocalStorageTokenStore(IJSRuntime jsRuntime) : ITokenStore
{
    private const string TokenKey = "amphora_auth_token";

    public async Task<string?> GetTokenAsync() =>
        await jsRuntime.InvokeAsync<string?>("localStorage.getItem", TokenKey);

    public async Task SaveTokenAsync(string token) =>
        await jsRuntime.InvokeVoidAsync("localStorage.setItem", TokenKey, token);

    public async Task ClearTokenAsync() =>
        await jsRuntime.InvokeVoidAsync("localStorage.removeItem", TokenKey);
}
