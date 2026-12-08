namespace Contracts.Features.Items;

public static class ItemValidationRules
{
    public static IRuleBuilderOptions<T, string> ItemName<T>(this IRuleBuilderInitial<T, string> ruleBuilder) =>
        ruleBuilder.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(Item.NameMaxLength).WithMessage($"Name must be {Item.NameMaxLength} characters or fewer.");

    public static IRuleBuilderOptions<T, string> ItemDescription<T>(this IRuleBuilder<T, string> ruleBuilder) =>
        ruleBuilder.MaximumLength(Item.DescriptionMaxLength).WithMessage($"Description must be {Item.DescriptionMaxLength} characters or fewer.");
}
