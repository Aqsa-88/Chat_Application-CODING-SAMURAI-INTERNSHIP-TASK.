using System.Security.Claims;
namespace Elite_Services_Hub.Model
{
    public static class Claims
    {
        public static string GetUserId(this ClaimsPrincipal principal)
        {
            return principal.FindFirstValue(ClaimTypes.NameIdentifier);
        }
    }
}
