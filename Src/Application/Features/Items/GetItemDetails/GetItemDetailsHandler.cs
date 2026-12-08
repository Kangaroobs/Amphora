using Contracts.Features.Items.GetItemDetails;

namespace Application.Features.Items.GetItemDetails;

public sealed class GetItemDetailsHandler(IAmphoraDbContext context) : IRequestHandler<GetItemDetailsQuery, ItemDetailsDto>
{
    public async Task<ItemDetailsDto> Handle(GetItemDetailsQuery request, CancellationToken cancellationToken = default)
    {
        var item = await context.Items
            .Where(i => i.Id == request.Id)
            .Select(i => new ItemDetailsDto(i.Id, i.Name, i.Description, i.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken);

        if (item is null)
            throw new InvalidOperationException("Item not found.");

        return item;
    }
}
