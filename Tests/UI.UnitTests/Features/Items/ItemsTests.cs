using Bunit.TestDoubles;
using Contracts.Features.Items.GetItemDetails;
using Contracts.Features.Items.GetItems;
using Microsoft.Extensions.DependencyInjection;
using UI.Features.Items;
using UI.Features.Settings;
using UI.State;
using ItemsPage = UI.Features.Items.Items;

namespace UI.UnitTests.Features.Items;

public class ItemsTests : TestContext
{
    public ItemsTests() => JSInterop.Mode = JSRuntimeMode.Loose;

    [Fact]
    public async Task Clicking_Item_Card_Navigates_To_Item_Details_Page()
    {
        var itemId = Guid.NewGuid();
        var createdAt = DateTime.UtcNow.AddDays(-1);

        var dispatcher = new FakeDispatcher()
            .When<GetItemsQuery, IReadOnlyList<ItemDto>>(_ =>
                [new ItemDto(itemId, "Roast chicken", createdAt)])
            .When<GetItemDetailsQuery, ItemDetailsDto>(_ =>
                new ItemDetailsDto(itemId, "Roast chicken", "Leftovers", createdAt));

        Services.AddSingleton(new AppState(new ItemsState(dispatcher), new SettingsState(), new NavigationUiState()));

        var cut = RenderComponent<ItemsPage>();

        await cut.InvokeAsync(() => cut.Find(".entity-card").Click());

        var navigationManager = Services.GetRequiredService<FakeNavigationManager>();
        new Uri(navigationManager.Uri).AbsolutePath.Should().Be($"/items/{itemId}");
    }

    [Fact]
    public async Task Clearing_Selection_While_Viewing_An_Item_Navigates_Back_To_The_List()
    {
        var itemId = Guid.NewGuid();
        var createdAt = DateTime.UtcNow.AddDays(-1);

        var dispatcher = new FakeDispatcher()
            .When<GetItemsQuery, IReadOnlyList<ItemDto>>(_ =>
                [new ItemDto(itemId, "Roast chicken", createdAt)])
            .When<GetItemDetailsQuery, ItemDetailsDto>(_ =>
                new ItemDetailsDto(itemId, "Roast chicken", "Leftovers", createdAt));

        var appState = new AppState(new ItemsState(dispatcher), new SettingsState(), new NavigationUiState());
        Services.AddSingleton(appState);

        var cut = RenderComponent<ItemsPage>(p => p.Add(x => x.Id, itemId));

        await cut.InvokeAsync(() => appState.Items.ClearSelection());

        var navigationManager = Services.GetRequiredService<FakeNavigationManager>();
        new Uri(navigationManager.Uri).AbsolutePath.Should().Be("/");
    }
}
