namespace Application.Abstractions.Identity;

public interface ICurrentUserAccessor
{
    Guid UserId { get; }
}
