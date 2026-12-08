using Application.Abstractions.Persistence;
using Application.Features.Items.DeleteItem;
using Contracts.Features.Items.DeleteItem;
using Microsoft.EntityFrameworkCore;

namespace Application.UnitTests.Features.Items.DeleteItem;

public class HandlerTests
{
    private readonly IAmphoraDbContext _context;
    private readonly DeleteItemHandler _handler;

    public HandlerTests()
    {
        var fixture = new TestFixture();
        _context = fixture.AmphoraDbContext;
        _handler = new DeleteItemHandler(_context);
    }

    [Fact]
    public async Task Returns_False_When_Item_Does_Not_Exist()
    {
        var result = await _handler.Handle(new DeleteItemCommand(Guid.NewGuid()));

        result.Should().BeFalse();
    }

    [Fact]
    public async Task Removes_The_Item()
    {
        var item = ItemFaker.Generate();
        await _context.Items.AddAsync(item);
        await _context.SaveChangesAsync();

        var result = await _handler.Handle(new DeleteItemCommand(item.Id));

        result.Should().BeTrue();
        (await _context.Items.AnyAsync(i => i.Id == item.Id)).Should().BeFalse();
    }
}
