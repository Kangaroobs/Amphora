using Api.Endpoints;

namespace Api.Extensions;

public static class SwaggerExtensions
{
    public static WebApplicationBuilder AddAmphoraSwagger(this WebApplicationBuilder builder)
    {
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            // Auto-mapped [HttpRoute] endpoints take an HttpContext, so describe their path/body parameters here.
            options.OperationFilter<RequestRouteOperationFilter>();
        });

        return builder;
    }
}
