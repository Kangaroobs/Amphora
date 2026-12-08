using Api.Endpoints;
using Microsoft.OpenApi;

namespace Api.Extensions;

public static class SwaggerExtensions
{
    public static WebApplicationBuilder AddAmphoraSwagger(this WebApplicationBuilder builder)
    {
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Paste the access token returned from /api/auth/login."
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
            });

            // Auto-mapped [HttpRoute] endpoints take an HttpContext, so describe their path/body parameters here.
            options.OperationFilter<RequestRouteOperationFilter>();
        });

        return builder;
    }
}
