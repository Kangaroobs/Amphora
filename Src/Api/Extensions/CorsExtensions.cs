namespace Api.Extensions;

public static class CorsExtensions
{
    public const string PolicyName = "Wasm";

    public static WebApplicationBuilder AddAmphoraCors(this WebApplicationBuilder builder)
    {
        var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

        builder.Services.AddCors(options => options.AddPolicy(PolicyName, policy =>
        {
            policy.AllowAnyHeader().AllowAnyMethod();

            if (corsOrigins.Length > 0)
                policy.WithOrigins(corsOrigins);
            else if (builder.Environment.IsDevelopment())
                policy.SetIsOriginAllowed(_ => true); // dev convenience: allow any localhost port when none are configured
        }));

        return builder;
    }
}
