namespace Contracts.Features.Items.DeleteItem;

[HttpRoute("DELETE", "/api/items/{id}")]
public sealed record DeleteItemCommand(Guid Id) : IRequest<bool>;
