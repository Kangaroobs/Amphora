using Application.Abstractions.Persistence;
using Application.Features.Items.GetItemDetails;
using Contracts.Features.Items.GetItemDetails;

namespace Application.UnitTests.Features.Items.GetItemDetails;

public class HandlerTests
{
    private readonly IAmphoraDbContext _context;
    private readonly GetItemDetailsHandler _handler;

    public HandlerTests()
    {
        var fixture = new TestFixture();
        _context = fixture.AmphoraDbContext;
        _handler = new GetItemDetailsHandler(_context);
    }

    [Fact]
    public async Task Throws_When_Item_Does_Not_Exist()
    {
        var act = () => _handler.Handle(new GetItemDetailsQuery(Guid.NewGuid()));

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("Item not found.");
    }

    [Fact]
    public async Task Returns_Details_For_The_Item()
    {
        var item = ItemFaker.Generate();
        await _context.Items.AddAsync(item);
        await _context.SaveChangesAsync();

        var details = await _handler.Handle(new GetItemDetailsQuery(item.Id));

        details.Id.Should().Be(item.Id);
        details.Name.Should().Be(item.Name);
        details.Description.Should().Be(item.Description);
        details.CreatedAt.Should().Be(item.CreatedAt);
    }
}
