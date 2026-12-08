using Application.Abstractions.Persistence;
using Application.Features.Items.EditItem;
using Contracts.Features.Items.EditItem;
using Microsoft.EntityFrameworkCore;

namespace Application.UnitTests.Features.Items.EditItem;

public class HandlerTests
{
    private readonly IAmphoraDbContext _context;
    private readonly EditItemHandler _handler;

    public HandlerTests()
    {
        var fixture = new TestFixture();
        _context = fixture.AmphoraDbContext;
        _handler = new EditItemHandler(_context);
    }

    [Fact]
    public async Task Returns_False_When_Item_Does_Not_Exist()
    {
        var result = await _handler.Handle(new EditItemCommand(new EditItemViewModel(Guid.NewGuid(), "Name", "", DateTime.Now)));

        result.Should().BeFalse();
    }

    [Fact]
    public async Task Updates_Item_Values()
    {
        var item = ItemFaker.Generate();
        await _context.Items.AddAsync(item);
        await _context.SaveChangesAsync();

        var createdAt = DateTime.Now.AddDays(-5);
        var result = await _handler.Handle(new EditItemCommand(new EditItemViewModel(item.Id, "Renamed item", "New description", createdAt)));

        result.Should().BeTrue();

        var updated = await _context.Items.FirstAsync(i => i.Id == item.Id);
        updated.Name.Should().Be("Renamed item");
        updated.Description.Should().Be("New description");
        updated.CreatedAt.Should().Be(createdAt);
    }
}
