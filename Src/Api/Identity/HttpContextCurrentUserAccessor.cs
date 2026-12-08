using System.Security.Claims;
using Application.Abstractions.Identity;

namespace Api.Identity;

public sealed class HttpContextCurrentUserAccessor(IHttpContextAccessor httpContextAccessor) : ICurrentUserAccessor
{
    public Guid UserId
    {
        get
        {
            var userIdClaim = httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userIdClaim is null || !Guid.TryParse(userIdClaim, out var userId))
                throw new InvalidOperationException("No authenticated user is available on the current request.");

            return userId;
        }
    }
}
