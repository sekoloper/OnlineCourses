using System.Security.Claims;

namespace CourseService.Auth;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user) =>
                    Guid.Parse(user.FindFirst("sub")!.Value);
}