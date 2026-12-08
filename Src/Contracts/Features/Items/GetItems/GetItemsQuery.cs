namespace Contracts.Features.Items.GetItems;

[HttpRoute("GET", "/api/items")]
public sealed record GetItemsQuery : IRequest<IReadOnlyList<ItemDto>>;

public sealed record ItemDto(Guid Id, string Name, DateTime CreatedAt);
