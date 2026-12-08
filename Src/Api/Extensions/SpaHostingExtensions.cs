using Microsoft.AspNetCore.StaticFiles;

namespace Api.Extensions;

public static class SpaHostingExtensions
{
    /// <summary>
    /// Serves the published Blazor WASM app (copied into wwwroot by the Docker build) as static files.
    /// Blazor's framework assets use extensions the default content type provider does not recognize.
    /// </summary>
    public static WebApplication UseSpaStaticFiles(this WebApplication app)
    {
        var contentTypeProvider = new FileExtensionContentTypeProvider();
        contentTypeProvider.Mappings[".dll"] = "application/octet-stream";
        contentTypeProvider.Mappings[".blat"] = "application/octet-stream";
        contentTypeProvider.Mappings[".dat"] = "application/octet-stream";
        contentTypeProvider.Mappings[".webcil"] = "application/octet-stream";
        contentTypeProvider.Mappings[".wasm"] = "application/wasm";

        app.UseDefaultFiles();
        app.UseStaticFiles(new StaticFileOptions { ContentTypeProvider = contentTypeProvider });

        return app;
    }

    /// <summary>Client-side routes (e.g. /login) have no API endpoint; let the Blazor router handle them via the WASM shell.</summary>
    public static WebApplication MapSpaFallback(this WebApplication app)
    {
        app.MapFallbackToFile("index.html");
        return app;
    }
}
