using Contracts.Features.Items.EditItem;
using Infrastructure.Persistence;
using UI.Features.Items;

namespace UI.UnitTests.Features.Items;

public class ItemsStateTests : IDisposable
{
    private readonly ItemsStateFixture _fixture;
    private readonly AmphoraDbContext _context;
    private readonly ItemsState _sut;

    public ItemsStateTests()
    {
        _fixture = new ItemsStateFixture();
        _context = _fixture.DbContext;
        _sut = _fixture.Sut;
    }

    [Fact]
    public async Task EditAsync_Refreshes_SelectedItemDetails_When_Edited_Item_Is_Selected()
    {
        var item = ItemFaker.Generate();
        await _context.Items.AddAsync(item);
        await _context.SaveChangesAsync();

        await _sut.LoadAsync();
        await _sut.SelectAsync(item.Id);

        var viewModel = new EditItemViewModel(item.Id, "Renamed item", "New description", DateTime.Now);

        var result = await _sut.EditAsync(viewModel);

        result.Should().BeTrue();
        _sut.SelectedItemDetails.Should().NotBeNull();
        _sut.SelectedItemDetails!.Name.Should().Be("Renamed item");
        _sut.All.Should().ContainSingle(i => i.Id == item.Id && i.Name == "Renamed item");
    }

    [Fact]
    public async Task EditAsync_Returns_False_And_Does_Not_Refresh_State_When_Item_Does_Not_Exist()
    {
        await _sut.LoadAsync();

        var changeRaised = false;
        _sut.OnChange += () => changeRaised = true;

        var viewModel = new EditItemViewModel(Guid.NewGuid(), "Renamed item", "New description", DateTime.Now);

        var result = await _sut.EditAsync(viewModel);

        result.Should().BeFalse();
        changeRaised.Should().BeFalse();
        _sut.All.Should().BeEmpty();
    }

    [Fact]
    public async Task DeleteAsync_Clears_Selection_When_Deleted_Item_Is_Selected()
    {
        var item = ItemFaker.Generate();
        await _context.Items.AddAsync(item);
        await _context.SaveChangesAsync();

        await _sut.LoadAsync();
        await _sut.SelectAsync(item.Id);

        var result = await _sut.DeleteAsync(item.Id);

        result.Should().BeTrue();
        _sut.SelectedItemId.Should().BeNull();
        _sut.SelectedItemDetails.Should().BeNull();
        _sut.All.Should().BeEmpty();
    }

    [Fact]
    public async Task DeleteAsync_Returns_False_And_Leaves_State_Untouched_When_Item_Does_Not_Exist()
    {
        var item = ItemFaker.Generate();
        await _context.Items.AddAsync(item);
        await _context.SaveChangesAsync();

        await _sut.LoadAsync();
        await _sut.SelectAsync(item.Id);

        var result = await _sut.DeleteAsync(Guid.NewGuid());

        result.Should().BeFalse();
        _sut.SelectedItemId.Should().Be(item.Id);
        _sut.All.Should().ContainSingle(i => i.Id == item.Id);
    }

    [Fact]
    public async Task LoadAsync_Does_Not_Refetch_When_Already_Loaded_And_Not_Forced()
    {
        await _sut.LoadAsync();
        _sut.All.Should().BeEmpty();

        var item = ItemFaker.Generate();
        await _context.Items.AddAsync(item);
        await _context.SaveChangesAsync();

        await _sut.LoadAsync();

        _sut.All.Should().BeEmpty();

        await _sut.LoadAsync(forceRefresh: true);

        _sut.All.Should().ContainSingle(i => i.Id == item.Id);
    }

    public void Dispose() => _fixture.Dispose();
}
