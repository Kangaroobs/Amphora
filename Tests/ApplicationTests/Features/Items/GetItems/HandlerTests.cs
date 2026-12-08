using Application.Abstractions.Persistence;
using Application.Features.Items.GetItems;
using Contracts.Features.Items.GetItems;

namespace Application.UnitTests.Features.Items.GetItems;

public class HandlerTests
{
    private readonly IAmphoraDbContext _context;
    private readonly GetItemsHandler _handler;

    public HandlerTests()
    {
        var fixture = new TestFixture();
        _context = fixture.AmphoraDbContext;
        _handler = new GetItemsHandler(_context);
    }

    [Fact]
    public async Task Returns_Empty_List_When_There_Are_No_Items()
    {
        var items = await _handler.Handle(new GetItemsQuery());

        items.Should().BeEmpty();
    }

    [Fact]
    public async Task Returns_Items_Oldest_First()
    {
        var newest = ItemFaker.Generate(daysOld: 1);
        var oldest = ItemFaker.Generate(daysOld: 10);
        await _context.Items.AddRangeAsync(newest, oldest);
        await _context.SaveChangesAsync();

        var items = await _handler.Handle(new GetItemsQuery());

        items.Select(i => i.Id).Should().Equal(oldest.Id, newest.Id);
    }
}
