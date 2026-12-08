using Api.Development;
using Api.Endpoints;
using Api.Extensions;
using Application;
using Infrastructure;
using Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default") ?? "Data Source=amphora.db";

builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString);
builder.AddAmphoraAuth(connectionString);
builder.AddAmphoraCors();
builder.AddAmphoraSwagger();
builder.Services.AddHealthChecks().AddDbContextCheck<AmphoraDbContext>();

var app = builder.Build();

app.MigrateDatabases();

if (app.Environment.IsDevelopment())
{
    await DevDataSeeder.SeedAsync(app.Services);

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAmphoraExceptionHandler();
app.UseSpaStaticFiles();

app.UseCors(CorsExtensions.PolicyName);
app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints();
app.MapRequestEndpoints(); // every [HttpRoute] request in Contracts becomes an authorized endpoint
app.MapHealthChecks("/health"); // unauthenticated liveness/DB-reachability check, e.g. for a reverse proxy or Tailscale monitoring
app.MapSpaFallback();

app.Run();

// Lets WebApplicationFactory<Program> in the test projects reach the entry point.
public partial class Program;
