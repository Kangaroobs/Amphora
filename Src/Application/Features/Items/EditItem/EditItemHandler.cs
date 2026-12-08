using Contracts.Features.Items.EditItem;

namespace Application.Features.Items.EditItem;

public sealed class EditItemHandler(IAmphoraDbContext context) : IRequestHandler<EditItemCommand, bool>
{
    public async Task<bool> Handle(EditItemCommand request, CancellationToken cancellationToken = default)
    {
        var item = await context.Items.FirstOrDefaultAsync(i => i.Id == request.ViewModel.Id, cancellationToken);

        if (item is null)
            return false;

        var viewModel = request.ViewModel;
        item.Edit(viewModel.Name, viewModel.Description, viewModel.CreatedAt);

        await context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
