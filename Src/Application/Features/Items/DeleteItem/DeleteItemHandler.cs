using Contracts.Features.Items.DeleteItem;

namespace Application.Features.Items.DeleteItem;

public sealed class DeleteItemHandler(IAmphoraDbContext context) : IRequestHandler<DeleteItemCommand, bool>
{
    public async Task<bool> Handle(DeleteItemCommand request, CancellationToken cancellationToken = default)
    {
        var item = await context.Items.FirstOrDefaultAsync(i => i.Id == request.Id, cancellationToken);

        if (item is null)
            return false;

        context.Items.Remove(item);
        await context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
