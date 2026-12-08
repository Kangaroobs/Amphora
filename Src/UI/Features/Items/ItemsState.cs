using Contracts.Abstractions.Messaging;
using Contracts.Features.Items.AddItem;
using Contracts.Features.Items.DeleteItem;
using Contracts.Features.Items.EditItem;
using Contracts.Features.Items.GetItemDetails;
using Contracts.Features.Items.GetItems;

namespace UI.Features.Items;

public sealed class ItemsState(IDispatcher dispatcher)
{
    public IReadOnlyList<ItemDto>? All { get; private set; }
    public Guid? SelectedItemId { get; private set; }
    public ItemDetailsDto? SelectedItemDetails { get; private set; }

    public event Action? OnChange;

    public async Task LoadAsync(bool forceRefresh = false)
    {
        if (!forceRefresh && All is not null)
            return;

        All = await dispatcher.Send(new GetItemsQuery());

        NotifyStateChanged();
    }

    public async Task SelectAsync(Guid id)
    {
        SelectedItemId = id;
        SelectedItemDetails = await dispatcher.Send(new GetItemDetailsQuery(id));

        NotifyStateChanged();
    }

    public void ClearSelection()
    {
        if (SelectedItemId is null)
            return;

        SelectedItemId = null;
        SelectedItemDetails = null;

        NotifyStateChanged();
    }

    public async Task<Guid> AddAsync(AddItemViewModel viewModel)
    {
        var id = await dispatcher.Send(new AddItemCommand(viewModel));
        All = await dispatcher.Send(new GetItemsQuery());

        NotifyStateChanged();

        return id;
    }

    public async Task<bool> EditAsync(EditItemViewModel viewModel)
    {
        var success = await dispatcher.Send(new EditItemCommand(viewModel));
        if (!success)
            return false;

        All = await dispatcher.Send(new GetItemsQuery());

        if (SelectedItemId == viewModel.Id)
            SelectedItemDetails = await dispatcher.Send(new GetItemDetailsQuery(viewModel.Id));

        NotifyStateChanged();

        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var success = await dispatcher.Send(new DeleteItemCommand(id));
        if (!success)
            return false;

        All = await dispatcher.Send(new GetItemsQuery());

        if (SelectedItemId == id)
        {
            SelectedItemId = null;
            SelectedItemDetails = null;
        }

        NotifyStateChanged();

        return true;
    }

    public void Reset()
    {
        All = null;
        SelectedItemId = null;
        SelectedItemDetails = null;

        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
