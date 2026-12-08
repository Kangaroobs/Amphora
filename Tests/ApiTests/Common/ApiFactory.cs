using System.Net.Http.Headers;
using Microsoft.AspNetCore.Hosting;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Api.IntegrationTests.Common;

/// <summary>
/// Boots the real Api (Development environment, so appsettings.Development.json supplies the JWT key and the dev seeder
/// runs) against a throwaway SQLite file, so every test class gets an isolated database.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"app-tests-{Guid.NewGuid():N}.db");

    /// <summary>Set via an object initializer before the first request; the Api reads it while starting up.</summary>
    public bool AllowRegistration { get; init; } = true;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Default", $"Data Source={_databasePath}");
        builder.UseSetting("Auth:AllowRegistration", AllowRegistration ? "true" : "false");
    }

    /// <summary>Registers a fresh user over HTTP and returns a client that carries their bearer token.</summary>
    public async Task<HttpClient> CreateAuthenticatedClientAsync()
    {
        var client = CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/register", new { Email = $"{Guid.NewGuid():N}@test.local", Password = "Password123!" });
        response.EnsureSuccessStatusCode();

        var auth = (await response.Content.ReadFromJsonAsync<AuthResponse>())!;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);

        return client;
    }

    public sealed record AuthResponse(string AccessToken, DateTime ExpiresAtUtc);

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (!disposing)
            return;

        // SQLite pools connections; release them so the file can be deleted.
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();

        foreach (var path in new[] { _databasePath, _databasePath + "-shm", _databasePath + "-wal" })
        {
            try { File.Delete(path); } catch (IOException) { /* best effort: temp dir */ }
        }
    }
}
