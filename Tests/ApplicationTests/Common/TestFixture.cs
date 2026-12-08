namespace Application.UnitTests.Common;

public sealed class TestFixture : IDisposable
{
    internal AmphoraDbContext AmphoraDbContext { get; }

    public TestFixture()
    {
        AmphoraDbContext = AmphoraDbContextFactory.Create();
    }

    public void Dispose()
    {
        AmphoraDbContextFactory.Destroy(AmphoraDbContext);
    }
}