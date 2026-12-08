namespace Client.Auth;

public sealed record AuthResult(bool Succeeded, IReadOnlyList<string> Errors);

public interface IAuthService
{
    Task<bool> IsAuthenticatedAsync();
    Task<AuthResult> LoginAsync(string email, string password);
    Task<AuthResult> RegisterAsync(string email, string password);
    Task LogoutAsync();
}
