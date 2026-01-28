using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace UrbanStore.Filters
{
    public class AuthorizeAdminAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var role = context.HttpContext.Request.Cookies["Role"];

            Console.WriteLine($"[AUTH-FILTER] Path = {context.HttpContext.Request.Path}");
            Console.WriteLine($"[AUTH-FILTER] Role cookie = {role}");

            if (string.IsNullOrEmpty(role) || role != "Admin")
            {
                Console.WriteLine("[AUTH-FILTER] ❌ Access denied. Redirecting to Login");
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return; // Ensure we return after setting result
            }

            Console.WriteLine("[AUTH-FILTER] ✅ Admin access granted");
            base.OnActionExecuting(context);
        }
    }
}
