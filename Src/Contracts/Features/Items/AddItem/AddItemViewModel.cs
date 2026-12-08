namespace Contracts.Features.Items.AddItem;

public sealed record AddItemViewModel(string Name, string Description, DateTime CreatedAt);

public sealed class AddItemViewModelValidator : AbstractValidator<AddItemViewModel>
{
    public AddItemViewModelValidator()
    {
        RuleFor(x => x.Name).ItemName();
        RuleFor(x => x.Description).ItemDescription();
        RuleFor(x => x.CreatedAt).NotEqual(default(DateTime)).WithMessage("Created at is required.");
    }
}
