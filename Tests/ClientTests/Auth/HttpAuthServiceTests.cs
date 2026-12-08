using System.Net;
using Client.Auth;
using Client.UnitTests.Common;
using FluentAssertions;

namespace Client.UnitTests.Auth;

public class HttpAuthServiceTests
{
    private sealed class InMemoryTokenStore : ITokenStore
    {
        public string? Token { get; private set; }

        public Task<string?> GetTokenAsync() => Task.FromResult(Token);

        public Task SaveTokenAsync(string token)
        {
            Token = token;
            return Task.CompletedTask;
        }

        public Task ClearTokenAsync()
        {
            Token = null;
            return Task.CompletedTask;
        }
    }

    private static (HttpAuthService Service, InMemoryTokenStore Store, RecordingHandler Handler) Create(
        HttpStatusCode statusCode, string? responseContent = null)
    {
        var handler = new RecordingHandler(statusCode, responseContent);
        var store = new InMemoryTokenStore();
        var client = new HttpClient(handler) { BaseAddress = new Uri("https://app.test") };
        return (new HttpAuthService(client, store), store, handler);
    }

    private const string TokenResponse = "{\"accessToken\":\"jwt-token\",\"expiresAtUtc\":\"2030-01-01T00:00:00Z\"}";

    [Fact]
    public async Task Login_Stores_The_Token_And_Succeeds()
    {
        var (service, store, handler) = Create(HttpStatusCode.OK, TokenResponse);

        var result = await service.LoginAsync("a@b.com", "password1");

        result.Succeeded.Should().BeTrue();
        store.Token.Should().Be("jwt-token");
        handler.LastRequest!.RequestUri!.AbsolutePath.Should().Be("/api/auth/login");
        handler.LastBody.Should().Contain("a@b.com");
    }

    [Fact]
    public async Task Login_Fails_Without_Storing_A_Token_On_Bad_Credentials()
    {
        var (service, store, _) = Create(HttpStatusCode.Unauthorized);

        var result = await service.LoginAsync("a@b.com", "wrong");

        result.Succeeded.Should().BeFalse();
        result.Errors.Should().ContainSingle("Invalid email or password.");
        store.Token.Should().BeNull();
    }

    [Fact]
    public async Task Register_Stores_The_Token_And_Succeeds()
    {
        var (service, store, handler) = Create(HttpStatusCode.OK, TokenResponse);

        var result = await service.RegisterAsync("a@b.com", "password1");

        result.Succeeded.Should().BeTrue();
        store.Token.Should().Be("jwt-token");
        handler.LastRequest!.RequestUri!.AbsolutePath.Should().Be("/api/auth/register");
    }

    [Fact]
    public async Task Register_Surfaces_The_Server_Errors()
    {
        var (service, store, _) = Create(HttpStatusCode.BadRequest, "{\"errors\":[\"Password too short.\",\"Email taken.\"]}");

        var result = await service.RegisterAsync("a@b.com", "x");

        result.Succeeded.Should().BeFalse();
        result.Errors.Should().Equal("Password too short.", "Email taken.");
        store.Token.Should().BeNull();
    }

    [Fact]
    public async Task IsAuthenticated_Follows_The_Stored_Token_And_Logout_Clears_It()
    {
        var (service, store, _) = Create(HttpStatusCode.OK, TokenResponse);

        (await service.IsAuthenticatedAsync()).Should().BeFalse();

        await service.LoginAsync("a@b.com", "password1");
        (await service.IsAuthenticatedAsync()).Should().BeTrue();

        await service.LogoutAsync();
        (await service.IsAuthenticatedAsync()).Should().BeFalse();
        store.Token.Should().BeNull();
    }
}
