using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Api.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Api.IntegrationTests.Auth;

public class JwtTokenServiceTests
{
    private const string Key = "a-test-only-signing-key-that-is-at-least-32-bytes-long";

    private static JwtTokenService CreateService(int expiryMinutes = 60) =>
        new(Options.Create(new JwtOptions { Issuer = "test-issuer", Audience = "test-audience", Key = Key, ExpiryMinutes = expiryMinutes }));

    private static ApplicationUser NewUser() => new() { Id = Guid.NewGuid(), UserName = "a@b.com", Email = "a@b.com" };

    [Fact]
    public void IssueToken_Carries_The_User_Id_And_Email_Claims()
    {
        var user = NewUser();

        var token = new JwtSecurityTokenHandler().ReadJwtToken(CreateService().IssueToken(user).AccessToken);

        token.Claims.Should().Contain(c => c.Type == JwtRegisteredClaimNames.Sub && c.Value == user.Id.ToString());
        token.Claims.Should().Contain(c => c.Type == JwtRegisteredClaimNames.Email && c.Value == "a@b.com");
        token.Issuer.Should().Be("test-issuer");
        token.Audiences.Should().ContainSingle("test-audience");
    }

    [Fact]
    public void IssueToken_Expires_After_The_Configured_Lifetime()
    {
        var issued = CreateService(expiryMinutes: 30).IssueToken(NewUser());

        issued.ExpiresAtUtc.Should().BeCloseTo(DateTime.UtcNow.AddMinutes(30), TimeSpan.FromSeconds(10));
    }

    [Fact]
    public void IssueToken_Is_Signed_With_The_Configured_Key()
    {
        var user = NewUser();
        var accessToken = CreateService().IssueToken(user).AccessToken;

        var principal = new JwtSecurityTokenHandler().ValidateToken(accessToken, new TokenValidationParameters
        {
            ValidIssuer = "test-issuer",
            ValidAudience = "test-audience",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key)),
        }, out _);

        principal.FindFirst(ClaimTypes.NameIdentifier)!.Value.Should().Be(user.Id.ToString());
    }

    [Fact]
    public void IssueToken_Produces_A_Different_Token_Each_Time()
    {
        var service = CreateService();
        var user = NewUser();

        service.IssueToken(user).AccessToken.Should().NotBe(service.IssueToken(user).AccessToken);
    }
}
