using Application;
using Contracts.Abstractions.Messaging;
using Application.Abstractions.Persistence;
using Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using UI.Features.Items;

namespace UI.UnitTests.Common;

internal sealed class ItemsStateFixture : IDisposable
{
    private readonly ServiceProvider _provider;

    public AmphoraDbContext DbContext { get; }
    public ItemsState Sut { get; }

    public ItemsStateFixture()
    {
        DbContext = AmphoraDbContextFactory.Create();

        var services = new ServiceCollection();
        services.AddApplication();
        services.AddScoped<IAmphoraDbContext>(_ => DbContext);

        _provider = services.BuildServiceProvider();
        Sut = new ItemsState(_provider.GetRequiredService<IDispatcher>());
    }

    public void Dispose()
    {
        DbContext.Database.EnsureDeleted();
        DbContext.Dispose();
        _provider.Dispose();
    }
}