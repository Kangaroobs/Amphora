using Client.Auth;

namespace Mobile;

public sealed class SecureStorageTokenStore : ITokenStore
{
    private const string TokenKey = "amphora_auth_token";

    public Task<string?> GetTokenAsync() => SecureStorage.Default.GetAsync(TokenKey);

    public Task SaveTokenAsync(string token) => SecureStorage.Default.SetAsync(TokenKey, token);

    public Task ClearTokenAsync()
    {
        SecureStorage.Default.Remove(TokenKey);
        return Task.CompletedTask;
    }
}
