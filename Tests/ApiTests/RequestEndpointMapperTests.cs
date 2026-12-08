using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Http.Json;
using Api.IntegrationTests.Common;
using Client;
using Contracts.Abstractions.Messaging;
using Contracts.Features.Items.AddItem;
using Contracts.Features.Items.DeleteItem;
using Contracts.Features.Items.EditItem;
using Contracts.Features.Items.GetItemDetails;
using Contracts.Features.Items.GetItems;

namespace Api.IntegrationTests;

/// <summary>
/// Round-trips real requests through the client's HttpDispatcher into the real Api, which proves the client-side
/// [HttpRoute] rules and the server-side endpoint mapper agree with each other.
/// </summary>
public class RequestEndpointMapperTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public RequestEndpointMapperTests(ApiFactory factory) => _factory = factory;

    private HttpDispatcher CreateDispatcher() => new(_factory.CreateClient());

    [Fact]
    public async Task Every_HttpRoute_Request_Is_Mapped()
    {
        var client = _factory.CreateClient();
        var routes = RequestRoute.Discover(typeof(IDispatcher).Assembly).ToList();

        routes.Should().NotBeEmpty();

        foreach (var route in routes)
        {
            var path = System.Text.RegularExpressions.Regex.Replace(route.Template, @"\{\w+\}", Guid.NewGuid().ToString());
            var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(route.Method), path));

            // An unmapped route falls through to the SPA fallback (text/html); a mapped one never does.
            response.Content.Headers.ContentType?.MediaType.Should().NotBe("text/html",
                $"{route.Method} {route.Template} ({route.RequestType.Name}) must be mapped, not caught by the SPA fallback");
        }
    }

    [Fact]
    public async Task Item_Lifecycle_Round_Trips_Through_The_Dispatcher()
    {
        var dispatcher = CreateDispatcher();
        var createdAt = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);

        var id = await dispatcher.Send(new AddItemCommand(new AddItemViewModel("First item", "A description", createdAt)));

        var list = await dispatcher.Send(new GetItemsQuery());
        list.Should().ContainSingle(i => i.Id == id && i.Name == "First item");

        var details = await dispatcher.Send(new GetItemDetailsQuery(id));
        details.Name.Should().Be("First item");
        details.Description.Should().Be("A description");

        (await dispatcher.Send(new EditItemCommand(new EditItemViewModel(id, "Renamed", "Changed", createdAt)))).Should().BeTrue();
        (await dispatcher.Send(new GetItemDetailsQuery(id))).Name.Should().Be("Renamed");

        (await dispatcher.Send(new DeleteItemCommand(id))).Should().BeTrue();
        (await dispatcher.Send(new GetItemsQuery())).Should().NotContain(i => i.Id == id);
    }

    [Fact]
    public async Task Missing_Items_Map_To_404_Semantics()
    {
        var dispatcher = CreateDispatcher();
        var missing = Guid.NewGuid();

        (await dispatcher.Send(new DeleteItemCommand(missing))).Should().BeFalse();
        (await dispatcher.Send(new EditItemCommand(new EditItemViewModel(missing, "Name", "", DateTime.UtcNow)))).Should().BeFalse();

        var act = () => dispatcher.Send(new GetItemDetailsQuery(missing));
        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("Item not found.");
    }

    [Fact]
    public async Task Invalid_Requests_Map_To_400_Validation_Errors()
    {
        var dispatcher = CreateDispatcher();

        // The client does not validate; the server's Dispatcher does, and HttpDispatcher surfaces it as a ValidationException.
        var act = () => dispatcher.Send(new AddItemCommand(new AddItemViewModel("", "", DateTime.UtcNow)));

        (await act.Should().ThrowAsync<ValidationException>()).Which.Message.Should().Contain("Name is required.");
    }

    [Fact]
    public async Task A_Missing_Or_Non_Json_Body_Is_A_400_Not_A_Server_Error()
    {
        var client = _factory.CreateClient();

        var noBody = await client.PostAsync("/api/items", content: null);
        var wrongType = await client.PostAsync("/api/items", new StringContent("hello", System.Text.Encoding.UTF8, "text/plain"));
        var badJson = await client.PostAsync("/api/items", new StringContent("{not json", System.Text.Encoding.UTF8, "application/json"));

        noBody.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        wrongType.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        badJson.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task A_Malformed_Route_Id_Is_A_400_Not_A_Server_Error()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/items/not-a-guid");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Swagger_Describes_The_Auto_Mapped_Endpoints()
    {
        var swagger = await _factory.CreateClient().GetStringAsync("/swagger/v1/swagger.json");

        swagger.Should().Contain("/api/items/{id}");
    }
}
