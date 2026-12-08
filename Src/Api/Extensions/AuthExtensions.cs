using System.Text;
using Api.Identity;
using Application.Abstractions.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Api.Extensions;

public static class AuthExtensions
{
    /// <summary>
    /// ASP.NET Identity + JWT bearer auth + the per-request ICurrentUserAccessor. Call after AddApplication(),
    /// so this registration replaces the single-user placeholder.
    /// </summary>
    public static WebApplicationBuilder AddAmphoraAuth(this WebApplicationBuilder builder, string connectionString)
    {
        var services = builder.Services;
        var configuration = builder.Configuration;

        services.AddDbContext<AmphoraIdentityDbContext>(options => options.UseSqlite(connectionString));

        services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AmphoraIdentityDbContext>()
            .AddSignInManager();

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddSingleton<JwtTokenService>();

        var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
            ?? throw new InvalidOperationException("Jwt configuration section is missing.");

        if (string.IsNullOrWhiteSpace(jwtOptions.Key))
            throw new InvalidOperationException("Jwt:Key must be configured (e.g. via the Jwt__Key environment variable) before the API can start.");

        // HS256 requires a key of at least 256 bits; a shorter key fails when a token is first signed,
        // not at startup, so users can end up half-registered (account created, token issuance 500s).
        if (Encoding.UTF8.GetByteCount(jwtOptions.Key) < 32)
            throw new InvalidOperationException("Jwt:Key must be at least 32 bytes (256 bits) once UTF-8 encoded for HS256 signing.");

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtOptions.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
            });

        services.AddAuthorization();

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserAccessor, HttpContextCurrentUserAccessor>();

        // Open sign-up is convenient in development but not on a public deploy: outside Development it must be
        // switched on explicitly (Auth__AllowRegistration=true), e.g. just long enough to create your account.
        services.AddSingleton(new AuthOptions(
            configuration.GetValue<bool?>($"{AuthOptions.SectionName}:AllowRegistration") ?? builder.Environment.IsDevelopment()));

        return builder;
    }
}
