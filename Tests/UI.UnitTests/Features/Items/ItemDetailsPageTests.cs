using Contracts.Features.Items.GetItemDetails;
using Contracts.Features.Items.GetItems;
using Microsoft.Extensions.DependencyInjection;
using UI.Features.Items;
using UI.Features.Items.Components.ItemDetails;
using UI.Features.Settings;
using UI.State;

namespace UI.UnitTests.Features.Items;

public class ItemDetailsPageTests : TestContext
{
    public ItemDetailsPageTests() => JSInterop.Mode = JSRuntimeMode.Loose;

    private async Task<(AppState AppState, Guid ItemId)> RegisterAppState()
    {
        var itemId = Guid.NewGuid();
        var createdAt = DateTime.UtcNow.AddDays(-1);

        var dispatcher = new FakeDispatcher()
            .When<GetItemsQuery, IReadOnlyList<ItemDto>>(_ =>
                [new ItemDto(itemId, "Roast chicken", createdAt)])
            .When<GetItemDetailsQuery, ItemDetailsDto>(_ =>
                new ItemDetailsDto(itemId, "Roast chicken", "Leftovers", createdAt));

        var appState = new AppState(new ItemsState(dispatcher), new SettingsState(), new NavigationUiState());
        await appState.Items.SelectAsync(itemId);
        Services.AddSingleton(appState);
        return (appState, itemId);
    }

    [Fact]
    public async Task Closing_Edit_Sheet_Shows_Details_Again_When_Item_Still_Selected()
    {
        await RegisterAppState();
        var cut = RenderComponent<ItemDetails>();

        await cut.InvokeAsync(() => cut.Find(".detail-page-edit-button").Click());

        cut.FindAll(".save-button").Should().ContainSingle();

        await cut.InvokeAsync(() => cut.Find(".cancel-button").Click());

        cut.Find(".detail-page-title").TextContent.Should().Be("Roast chicken");
        cut.FindAll(".save-button").Should().BeEmpty();
    }

    [Fact]
    public async Task Dismissing_Edit_Sheet_With_Escape_Clears_Selection()
    {
        var (appState, _) = await RegisterAppState();
        var cut = RenderComponent<ItemDetails>();

        await cut.InvokeAsync(() => cut.Find(".detail-page-edit-button").Click());
        await cut.InvokeAsync(() => cut.Find(".sheet").KeyDown("Escape"));

        appState.Items.SelectedItemId.Should().BeNull();
    }
}
