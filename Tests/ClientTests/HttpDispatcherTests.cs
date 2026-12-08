using System.Net;
using System.Text.Json;
using Client.UnitTests.Common;
using Contracts.Abstractions.Messaging;
using Contracts.Features.Items.AddItem;
using Contracts.Features.Items.DeleteItem;
using Contracts.Features.Items.GetItemDetails;
using FluentAssertions;

namespace Client.UnitTests;

public class HttpDispatcherTests
{
    // Local request types so the dispatcher's rules are tested independently of the sample Item feature.
    [HttpRoute("POST", "/api/things/{id}/archive")]
    private sealed record ArchiveThingCommand(Guid Id) : IRequest<bool>;

    [HttpRoute("POST", "/api/things/{id}/rename")]
    private sealed record RenameThingCommand(Guid Id, string Name, bool Pinned) : IRequest<Guid?>;

    private sealed record NoRouteQuery : IRequest<bool>;

    private static (HttpDispatcher Dispatcher, RecordingHandler Handler) CreateDispatcher(
        HttpStatusCode statusCode = HttpStatusCode.OK, string? responseContent = null)
    {
        var handler = new RecordingHandler(statusCode, responseContent);
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://app.test") };
        return (new HttpDispatcher(httpClient), handler);
    }

    [Fact]
    public async Task Send_SubstitutesRouteToken_ForSingleIdRequest()
    {
        var dto = new ItemDetailsDto(Guid.NewGuid(), "Milk", "", DateTime.UtcNow);
        var (dispatcher, handler) = CreateDispatcher(responseContent: JsonSerializer.Serialize(dto));
        var id = Guid.NewGuid();

        await dispatcher.Send(new GetItemDetailsQuery(id));

        handler.LastRequest!.Method.Should().Be(HttpMethod.Get);
        handler.LastRequest.RequestUri!.AbsolutePath.Should().Be($"/api/items/{id}");
    }

    [Fact]
    public async Task Send_SendsDelete_ForDeleteRequest()
    {
        var (dispatcher, handler) = CreateDispatcher();
        var id = Guid.NewGuid();

        var result = await dispatcher.Send(new DeleteItemCommand(id));

        result.Should().BeTrue();
        handler.LastRequest!.Method.Should().Be(HttpMethod.Delete);
        handler.LastRequest.RequestUri!.AbsolutePath.Should().Be($"/api/items/{id}");
    }

    [Fact]
    public async Task Send_PostsSinglePropertyAsBody_ForSinglePropertyCommand()
    {
        var (dispatcher, handler) = CreateDispatcher(responseContent: JsonSerializer.Serialize(Guid.NewGuid()));
        var viewModel = new AddItemViewModel("Milk", "", DateTime.UtcNow);

        await dispatcher.Send(new AddItemCommand(viewModel));

        handler.LastRequest!.Method.Should().Be(HttpMethod.Post);
        handler.LastRequest.RequestUri!.AbsolutePath.Should().Be("/api/items");
        handler.LastBody.Should().Contain("Milk");
    }

    [Fact]
    public async Task Send_SendsNoBody_ForZeroRemainingPropertyCommand()
    {
        var (dispatcher, handler) = CreateDispatcher();

        await dispatcher.Send(new ArchiveThingCommand(Guid.NewGuid()));

        handler.LastRequest!.Method.Should().Be(HttpMethod.Post);
        handler.LastRequest.Content.Should().BeNull();
    }

    [Fact]
    public async Task Send_ReturnsFalse_WhenBoolResponseIs404()
    {
        var (dispatcher, _) = CreateDispatcher(HttpStatusCode.NotFound);

        var result = await dispatcher.Send(new ArchiveThingCommand(Guid.NewGuid()));

        result.Should().BeFalse();
    }

    [Fact]
    public async Task Send_WrapsRemainingProperties_ForMultiPropertyBody()
    {
        var thingId = Guid.NewGuid();
        var (dispatcher, handler) = CreateDispatcher(responseContent: $"\"{Guid.NewGuid()}\"");

        await dispatcher.Send(new RenameThingCommand(thingId, "Soup", true));

        handler.LastRequest!.RequestUri!.AbsolutePath.Should().Be($"/api/things/{thingId}/rename");
        var json = JsonDocument.Parse(handler.LastBody!);
        json.RootElement.GetProperty("Name").GetString().Should().Be("Soup");
        json.RootElement.GetProperty("Pinned").GetBoolean().Should().BeTrue();
        json.RootElement.TryGetProperty("Id", out _).Should().BeFalse("the id travels in the path, not the body");
    }

    [Fact]
    public async Task Send_ReturnsNull_WhenNullableGuidResponseBodyIsEmpty()
    {
        var (dispatcher, _) = CreateDispatcher(HttpStatusCode.OK, responseContent: null);

        var result = await dispatcher.Send(new RenameThingCommand(Guid.NewGuid(), "Soup", false));

        result.Should().BeNull();
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest, typeof(System.ComponentModel.DataAnnotations.ValidationException))]
    [InlineData(HttpStatusCode.NotFound, typeof(InvalidOperationException))]
    [InlineData(HttpStatusCode.Unauthorized, typeof(UnauthorizedAccessException))]
    [InlineData(HttpStatusCode.InternalServerError, typeof(HttpRequestException))]
    public async Task Send_MapsErrorStatusToException(HttpStatusCode statusCode, Type expectedException)
    {
        var (dispatcher, _) = CreateDispatcher(statusCode, responseContent: "{\"message\":\"nope\"}");

        var act = () => dispatcher.Send(new GetItemDetailsQuery(Guid.NewGuid()));

        (await act.Should().ThrowAsync<Exception>()).Which.Should().BeOfType(expectedException).And.Subject.As<Exception>().Message.Should().Be("nope");
    }

    [Fact]
    public async Task Send_Throws_WhenRequestHasNoHttpRoute()
    {
        var (dispatcher, _) = CreateDispatcher();

        var act = () => dispatcher.Send(new NoRouteQuery());

        await act.Should().ThrowAsync<NotSupportedException>();
    }
}
