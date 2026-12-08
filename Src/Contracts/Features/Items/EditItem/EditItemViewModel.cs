namespace Contracts.Features.Items.EditItem;

public sealed record EditItemViewModel(Guid Id, string Name, string Description, DateTime CreatedAt);

public sealed class EditItemViewModelValidator : AbstractValidator<EditItemViewModel>
{
    public EditItemViewModelValidator()
    {
        RuleFor(x => x.Name).ItemName();
        RuleFor(x => x.Description).ItemDescription();
        RuleFor(x => x.CreatedAt).NotEqual(default(DateTime)).WithMessage("Created at is required.");
    }
}
