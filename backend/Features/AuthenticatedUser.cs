using System.Security.Claims;

namespace TaskManagement.Features;

public static class AuthenticatedUser
{
    public static int? GetId(ClaimsPrincipal principal)
    {
        return int.TryParse(principal.FindFirstValue("sub"), out var userId) && userId > 0
            ? userId
            : null;
    }
}
