using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Http.Json;
using Contracts.Abstractions.Messaging;

namespace Client;

public sealed class HttpDispatcher(HttpClient httpClient) : IDispatcher
{
    private sealed record ErrorResponse(string Message);

    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        var route = RequestRoute.For(request.GetType());
        var path = route.BuildPath(request);

        var response = route.Method switch
        {
            "GET" => await httpClient.GetAsync(path, cancellationToken),
            "DELETE" => await httpClient.DeleteAsync(path, cancellationToken),
            "POST" when route.BodyProperties.Count == 0 => await httpClient.PostAsync(path, content: null, cancellationToken),
            "POST" => await httpClient.PostAsJsonAsync(path, route.BuildBody(request), cancellationToken),
            "PUT" => await httpClient.PutAsJsonAsync(path, route.BuildBody(request), cancellationToken),
            _ => throw new NotSupportedException($"Unsupported HTTP method '{route.Method}'.")
        };

        return await ReadResponse<TResponse>(response);
    }

    private static async Task<TResponse> ReadResponse<TResponse>(HttpResponseMessage response)
    {
        if (typeof(TResponse) == typeof(bool))
            return (TResponse)(object)await ToBoolResult(response);

        await EnsureSuccess(response);

        if (typeof(TResponse) == typeof(Guid?))
        {
            // Results.Ok(null) writes an empty body rather than the JSON literal "null", so an empty
            // response here means "no value" rather than a parse failure.
            var content = await response.Content.ReadAsStringAsync();
            return (TResponse)(object?)(string.IsNullOrEmpty(content) ? (Guid?)null : Guid.Parse(content.Trim('"')))!;
        }

        return (await response.Content.ReadFromJsonAsync<TResponse>())!;
    }

    private static async Task<bool> ToBoolResult(HttpResponseMessage response)
    {
        if (response.StatusCode == HttpStatusCode.NotFound)
            return false;

        await EnsureSuccess(response);
        return true;
    }

    private static async Task EnsureSuccess(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
            return;

        var message = await TryReadErrorMessage(response);

        throw response.StatusCode switch
        {
            HttpStatusCode.BadRequest => new ValidationException(message),
            HttpStatusCode.NotFound => new InvalidOperationException(message),
            HttpStatusCode.Unauthorized => new UnauthorizedAccessException(message),
            _ => new HttpRequestException(message, null, response.StatusCode)
        };
    }

    private static async Task<string> TryReadErrorMessage(HttpResponseMessage response)
    {
        try
        {
            var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>();
            return payload?.Message ?? response.ReasonPhrase ?? "Request failed.";
        }
        catch
        {
            return response.ReasonPhrase ?? "Request failed.";
        }
    }
}
