using Application.Abstractions.Persistence;
using Application.Features.Items.AddItem;
using Contracts.Features.Items.AddItem;
using Microsoft.EntityFrameworkCore;

namespace Application.UnitTests.Features.Items.AddItem;

public class HandlerTests
{
    private readonly IAmphoraDbContext _context;
    private readonly AddItemHandler _handler;

    public HandlerTests()
    {
        var fixture = new TestFixture();
        _context = fixture.AmphoraDbContext;
        _handler = new AddItemHandler(_context);
    }

    [Fact]
    public async Task New_Item_Is_Added_To_Context_With_Correct_Values()
    {
        var createdAt = DateTime.Now;

        var id = await _handler.Handle(new AddItemCommand(new AddItemViewModel("First item", "A description", createdAt)));

        var item = await _context.Items.FirstAsync();

        item.Id.Should().Be(id);
        item.Name.Should().Be("First item");
        item.Description.Should().Be("A description");
        item.CreatedAt.Should().Be(createdAt);
    }
}
