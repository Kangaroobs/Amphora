namespace Application.Identity;

// Pre-auth placeholder: a host registering its own ICurrentUserAccessor after AddApplication() overrides this.
public sealed class SingleUserCurrentUserAccessor : ICurrentUserAccessor
{
    public Guid UserId => Guid.Empty;
}
