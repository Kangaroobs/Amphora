namespace Contracts.Features.Items.EditItem;

[HttpRoute("PUT", "/api/items")]
public sealed record EditItemCommand(EditItemViewModel ViewModel) : IRequest<bool>, IValidatableRequest
{
    public IReadOnlyList<string> Validate() => new EditItemViewModelValidator().Validate(ViewModel).Errors.Select(e => e.ErrorMessage).ToList();
}
