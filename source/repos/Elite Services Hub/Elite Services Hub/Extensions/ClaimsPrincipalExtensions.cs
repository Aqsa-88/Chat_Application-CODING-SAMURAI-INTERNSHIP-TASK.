using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Elite_Services_Hub.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static string GetUserId(this ClaimsPrincipal principal)
        {
            var user = principal.FindFirstValue(ClaimTypes.NameIdentifier);
            return user;
        }
        public static string GetTenant(this ClaimsPrincipal principal)
        {
            var tenant = principal.FindFirstValue(ClaimTypes.System);
            return tenant;
        }
    }
}
