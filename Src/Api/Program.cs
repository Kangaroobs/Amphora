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

app.MapRequestEndpoints(); // every [HttpRoute] request in Contracts becomes an endpoint
app.MapHealthChecks("/health"); // for a reverse proxy or Tailscale monitoring
app.MapSpaFallback();

app.Run();

// Lets WebApplicationFactory<Program> in the test projects reach the entry point.
public partial class Program;
