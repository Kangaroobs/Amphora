using Contracts.Features.Items.AddItem;

namespace Application.UnitTests.Features.Items.AddItem;

public class AddItemViewModelValidatorTests
{
    private static List<string> Validate(AddItemViewModel viewModel) =>
        new AddItemViewModelValidator().Validate(viewModel).Errors.Select(e => e.ErrorMessage).ToList();

    [Fact]
    public void Returns_No_Errors_For_Valid_View_Model()
    {
        Validate(new AddItemViewModel("First item", "A description", DateTime.Now)).Should().BeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Returns_Error_When_Name_Is_Missing(string? name)
    {
        Validate(new AddItemViewModel(name!, string.Empty, DateTime.Now)).Should().Contain("Name is required.");
    }

    [Fact]
    public void Returns_Error_When_Name_Exceeds_Max_Length()
    {
        var viewModel = new AddItemViewModel(new string('a', Item.NameMaxLength + 1), string.Empty, DateTime.Now);

        Validate(viewModel).Should().Contain($"Name must be {Item.NameMaxLength} characters or fewer.");
    }

    [Fact]
    public void Returns_Error_When_Description_Exceeds_Max_Length()
    {
        var viewModel = new AddItemViewModel("First item", new string('a', Item.DescriptionMaxLength + 1), DateTime.Now);

        Validate(viewModel).Should().Contain($"Description must be {Item.DescriptionMaxLength} characters or fewer.");
    }

    [Fact]
    public void Returns_Error_When_CreatedAt_Is_Default()
    {
        Validate(new AddItemViewModel("First item", string.Empty, default)).Should().Contain("Created at is required.");
    }
}
