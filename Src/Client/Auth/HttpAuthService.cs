using System.Net.Http.Json;

namespace Client.Auth;

public sealed class HttpAuthService(HttpClient httpClient, ITokenStore tokenStore) : IAuthService
{
    private sealed record LoginRequest(string Email, string Password);
    private sealed record RegisterRequest(string Email, string Password);
    private sealed record AuthResponse(string AccessToken, DateTime ExpiresAtUtc);
    private sealed record ErrorsResponse(IReadOnlyList<string> Errors);

    public async Task<bool> IsAuthenticatedAsync() =>
        await tokenStore.GetTokenAsync() is not null;

    public async Task<AuthResult> LoginAsync(string email, string password)
    {
        var response = await httpClient.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password));

        if (!response.IsSuccessStatusCode)
            return new AuthResult(false, ["Invalid email or password."]);

        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        await tokenStore.SaveTokenAsync(auth!.AccessToken);

        return new AuthResult(true, []);
    }

    public async Task<AuthResult> RegisterAsync(string email, string password)
    {
        var response = await httpClient.PostAsJsonAsync("/api/auth/register", new RegisterRequest(email, password));

        if (!response.IsSuccessStatusCode)
        {
            var errors = await response.Content.ReadFromJsonAsync<ErrorsResponse>();
            return new AuthResult(false, errors?.Errors ?? ["Registration failed."]);
        }

        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        await tokenStore.SaveTokenAsync(auth!.AccessToken);

        return new AuthResult(true, []);
    }

    public async Task LogoutAsync() => await tokenStore.ClearTokenAsync();
}
