using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Elite_Services_Hub.Extensions;

namespace Elite_Services_Hub.Actions
{
    public class ValidationFilterAttribute
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {

            var tenant = context.HttpContext.User.GetTenant();
            context.HttpContext.Request.Headers.TryGetValue("tenant", out var tenantId);
            if (tenant != tenantId)
            {
                context.Result = new UnauthorizedObjectResult("Login User does not belong to this tenant!");
                return;
            }

        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var tenant = context.HttpContext.User.GetTenant();
            context.HttpContext.Request.Headers.TryGetValue("tenant", out var tenantId);
            if (tenant != tenantId)
            {
                context.Result = new UnauthorizedObjectResult("Login User does not belong to this tenant!");
                return;
            }
        }

    }
}
