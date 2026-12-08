using System.Net;
using Client.Auth;
using Client.UnitTests.Common;
using FluentAssertions;

namespace Client.UnitTests.Auth;

public class AuthorizationMessageHandlerTests
{
    private sealed class InMemoryTokenStore(string? token = null) : ITokenStore
    {
        public string? Token { get; private set; } = token;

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

    private static HttpClient CreateClient(InMemoryTokenStore tokenStore, RecordingHandler inner) =>
        new(new AuthorizationMessageHandler(tokenStore) { InnerHandler = inner }) { BaseAddress = new Uri("https://app.test") };

    [Fact]
    public async Task Adds_Bearer_Header_When_A_Token_Is_Stored()
    {
        var inner = new RecordingHandler();
        var client = CreateClient(new InMemoryTokenStore("abc123"), inner);

        await client.GetAsync("/api/items");

        inner.LastRequest!.Headers.Authorization.Should().NotBeNull();
        inner.LastRequest.Headers.Authorization!.Scheme.Should().Be("Bearer");
        inner.LastRequest.Headers.Authorization.Parameter.Should().Be("abc123");
    }

    [Fact]
    public async Task Sends_No_Authorization_Header_When_No_Token_Is_Stored()
    {
        var inner = new RecordingHandler();
        var client = CreateClient(new InMemoryTokenStore(), inner);

        await client.GetAsync("/api/items");

        inner.LastRequest!.Headers.Authorization.Should().BeNull();
    }

    [Fact]
    public async Task Clears_The_Stored_Token_On_401()
    {
        var tokenStore = new InMemoryTokenStore("expired");
        var client = CreateClient(tokenStore, new RecordingHandler(HttpStatusCode.Unauthorized));

        await client.GetAsync("/api/items");

        tokenStore.Token.Should().BeNull();
    }

    [Fact]
    public async Task Keeps_The_Stored_Token_On_Other_Errors()
    {
        var tokenStore = new InMemoryTokenStore("valid");
        var client = CreateClient(tokenStore, new RecordingHandler(HttpStatusCode.InternalServerError));

        await client.GetAsync("/api/items");

        tokenStore.Token.Should().Be("valid");
    }
}
