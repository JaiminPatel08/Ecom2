using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace UrbanStore.Controllers
{
    public class BaseAdminController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var role = context.HttpContext.Request.Cookies["Role"];
            var userId = context.HttpContext.Request.Cookies["UserId"];

            // 1. Authentication & Authorization Check
            // Not logged in (no UserId) OR Not an Admin (Role != Admin)
            if (string.IsNullOrEmpty(userId) || role != "Admin")
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            // 2. Prevent Caching (Security for Admin Pages)
            // Ensures Back button doesn't show sensitive data after logout
            context.HttpContext.Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate";
            context.HttpContext.Response.Headers["Pragma"] = "no-cache";
            context.HttpContext.Response.Headers["Expires"] = "0";

            base.OnActionExecuting(context);
        }
    }
}
