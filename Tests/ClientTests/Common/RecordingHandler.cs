using System.Net;
using System.Text;

namespace Client.UnitTests.Common;

internal sealed class RecordingHandler(HttpStatusCode statusCode = HttpStatusCode.OK, string? responseContent = null) : HttpMessageHandler
{
    public HttpRequestMessage? LastRequest { get; private set; }
    public string? LastBody { get; private set; }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        LastRequest = request;
        LastBody = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);

        return new HttpResponseMessage(statusCode)
        {
            Content = responseContent is null ? null : new StringContent(responseContent, Encoding.UTF8, "application/json")
        };
    }
}
