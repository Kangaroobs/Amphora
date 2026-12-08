using Contracts.Features.Items.AddItem;

namespace Application.Features.Items.AddItem;

public sealed class AddItemHandler(IAmphoraDbContext context, ICurrentUserAccessor currentUserAccessor) : IRequestHandler<AddItemCommand, Guid>
{
    public async Task<Guid> Handle(AddItemCommand request, CancellationToken cancellationToken = default)
    {
        var item = new Item(currentUserAccessor.UserId, request.ViewModel.Name, request.ViewModel.Description, request.ViewModel.CreatedAt);
        await context.Items.AddAsync(item, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);

        return item.Id;
    }
}
