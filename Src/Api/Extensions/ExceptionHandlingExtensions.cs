using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;

namespace Api.Extensions;

public static class ExceptionHandlingExtensions
{
    /// <summary>
    /// Maps handler exceptions to the JSON { message } responses HttpDispatcher understands:
    /// ValidationException => 400, unreadable request => 400, InvalidOperationException (e.g. "not found") => 404,
    /// anything else => 500.
    /// </summary>
    public static WebApplication UseAmphoraExceptionHandler(this WebApplication app)
    {
        app.UseExceptionHandler(exceptionApp => exceptionApp.Run(async context =>
        {
            var error = context.Features.Get<IExceptionHandlerFeature>()?.Error;

            var (statusCode, message) = error switch
            {
                ValidationException validationException => (StatusCodes.Status400BadRequest, validationException.Message),
                JsonException or BadHttpRequestException => (StatusCodes.Status400BadRequest, "The request could not be read."),
                InvalidOperationException invalidOperationException => (StatusCodes.Status404NotFound, invalidOperationException.Message),
                _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
            };

            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsJsonAsync(new { message });
        }));

        return app;
    }
}
