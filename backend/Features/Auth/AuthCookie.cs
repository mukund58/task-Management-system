namespace TaskManagement.Features.Auth;

public static class AuthCookie
{
    public const string Name = "__Host-task-management-auth";

    public static CookieOptions CreateOptions(DateTimeOffset? expires = null)
    {
        return new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/",
            Expires = expires
        };
    }
}
