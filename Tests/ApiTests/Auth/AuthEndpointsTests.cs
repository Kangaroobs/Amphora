using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Api.Development;
using Api.IntegrationTests.Common;

namespace Api.IntegrationTests.Auth;

public class AuthEndpointsTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public AuthEndpointsTests(ApiFactory factory) => _factory = factory;

    private static string NewEmail() => $"{Guid.NewGuid():N}@test.local";

    [Fact]
    public async Task Register_Returns_A_Token_That_Unlocks_Protected_Endpoints()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/register", new { Email = NewEmail(), Password = "Password123!" });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var auth = (await response.Content.ReadFromJsonAsync<ApiFactory.AuthResponse>())!;
        auth.AccessToken.Should().NotBeNullOrWhiteSpace();
        auth.ExpiresAtUtc.Should().BeAfter(DateTime.UtcNow);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);
        (await client.GetAsync("/api/items")).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Register_Rejects_A_Duplicate_Email()
    {
        var client = _factory.CreateClient();
        var email = NewEmail();
        await client.PostAsJsonAsync("/api/auth/register", new { Email = email, Password = "Password123!" });

        var response = await client.PostAsJsonAsync("/api/auth/register", new { Email = email, Password = "Password123!" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await response.Content.ReadAsStringAsync()).Should().Contain("errors");
    }

    [Fact]
    public async Task Register_Rejects_A_Short_Password()
    {
        var response = await _factory.CreateClient().PostAsJsonAsync("/api/auth/register", new { Email = NewEmail(), Password = "short" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_Returns_A_Token_For_Valid_Credentials()
    {
        var client = _factory.CreateClient();
        var email = NewEmail();
        await client.PostAsJsonAsync("/api/auth/register", new { Email = email, Password = "Password123!" });

        var response = await client.PostAsJsonAsync("/api/auth/login", new { Email = email, Password = "Password123!" });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadFromJsonAsync<ApiFactory.AuthResponse>())!.AccessToken.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Login_Returns_401_For_A_Wrong_Password()
    {
        var client = _factory.CreateClient();
        var email = NewEmail();
        await client.PostAsJsonAsync("/api/auth/register", new { Email = email, Password = "Password123!" });

        var response = await client.PostAsJsonAsync("/api/auth/login", new { Email = email, Password = "WrongPassword1!" });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_Returns_401_For_An_Unknown_User()
    {
        var response = await _factory.CreateClient().PostAsJsonAsync("/api/auth/login", new { Email = NewEmail(), Password = "Password123!" });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Seeded_Dev_User_Can_Log_In_In_Development()
    {
        var response = await _factory.CreateClient().PostAsJsonAsync("/api/auth/login",
            new { Email = DevDataSeeder.DevUserEmail, Password = DevDataSeeder.DevUserPassword });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Protected_Endpoints_Return_401_Without_A_Token()
    {
        var response = await _factory.CreateClient().GetAsync("/api/items");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Protected_Endpoints_Return_401_For_A_Garbage_Token()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "not-a-jwt");

        (await client.GetAsync("/api/items")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Register_Returns_403_When_Registration_Is_Disabled()
    {
        using var factory = new ApiFactory { AllowRegistration = false };

        var response = await factory.CreateClient().PostAsJsonAsync("/api/auth/register", new { Email = NewEmail(), Password = "Password123!" });

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await response.Content.ReadAsStringAsync()).Should().Contain("Registration is currently disabled.");
    }
}
