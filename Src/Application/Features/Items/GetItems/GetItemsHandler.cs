using Contracts.Features.Items.GetItems;

namespace Application.Features.Items.GetItems;

public sealed class GetItemsHandler(IAmphoraDbContext context) : IRequestHandler<GetItemsQuery, IReadOnlyList<ItemDto>>
{
    public async Task<IReadOnlyList<ItemDto>> Handle(GetItemsQuery request, CancellationToken cancellationToken = default)
    {
        return await context.Items
            .OrderBy(i => i.CreatedAt)
            .Select(i => new ItemDto(i.Id, i.Name, i.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}
