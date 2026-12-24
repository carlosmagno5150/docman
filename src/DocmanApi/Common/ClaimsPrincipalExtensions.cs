using System.Security.Claims;

namespace DocmanApi.Common;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirstValue("sub");
        return Guid.TryParse(value, out var id)
            ? id
            : throw new ApiException(StatusCodes.Status401Unauthorized, "Invalid identity.", "The access token does not contain a valid user identifier.");
    }
}
