using Application.Abstractions.Identity;

namespace Application.UnitTests.Common;

internal sealed class StubCurrentUserAccessor(Guid userId) : ICurrentUserAccessor
{
    public Guid UserId { get; } = userId;
}
