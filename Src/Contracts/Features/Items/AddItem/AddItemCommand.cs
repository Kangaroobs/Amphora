namespace Contracts.Features.Items.AddItem;

[HttpRoute("POST", "/api/items")]
public sealed record AddItemCommand(AddItemViewModel ViewModel) : IRequest<Guid>, IValidatableRequest
{
    public IReadOnlyList<string> Validate() => new AddItemViewModelValidator().Validate(ViewModel).Errors.Select(e => e.ErrorMessage).ToList();
}
