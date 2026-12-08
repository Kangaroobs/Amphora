using Contracts.Features.Items.EditItem;

namespace Application.UnitTests.Features.Items.EditItem;

public class EditItemViewModelValidatorTests
{
    private static List<string> Validate(EditItemViewModel viewModel) =>
        new EditItemViewModelValidator().Validate(viewModel).Errors.Select(e => e.ErrorMessage).ToList();

    [Fact]
    public void Returns_No_Errors_For_Valid_View_Model()
    {
        Validate(new EditItemViewModel(Guid.NewGuid(), "First item", "A description", DateTime.Now)).Should().BeEmpty();
    }

    [Fact]
    public void Returns_Error_When_Name_Is_Missing()
    {
        Validate(new EditItemViewModel(Guid.NewGuid(), "", "", DateTime.Now)).Should().Contain("Name is required.");
    }

    [Fact]
    public void Returns_Error_When_CreatedAt_Is_Default()
    {
        Validate(new EditItemViewModel(Guid.NewGuid(), "First item", "", default)).Should().Contain("Created at is required.");
    }
}
