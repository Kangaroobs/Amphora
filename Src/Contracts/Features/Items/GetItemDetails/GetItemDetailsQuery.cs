namespace Contracts.Features.Items.GetItemDetails;

[HttpRoute("GET", "/api/items/{id}")]
public sealed record GetItemDetailsQuery(Guid Id) : IRequest<ItemDetailsDto>;

public sealed record ItemDetailsDto(Guid Id, string Name, string Description, DateTime CreatedAt);
