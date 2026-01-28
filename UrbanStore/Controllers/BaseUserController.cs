using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using UrbanStore.Data;

namespace UrbanStore.Controllers
{
    public class BaseUserController : Controller
    {
        private readonly UrbanStoreDbContext _context;

        public BaseUserController(UrbanStoreDbContext context)
        {
            _context = context;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var userIdCookie = Request.Cookies["UserId"];

            // 1. Check if Cookie Exists
            if (string.IsNullOrEmpty(userIdCookie))
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            // 2. Safe Parse
            if (!int.TryParse(userIdCookie, out int userId))
            {
                // Invalid format - likely tampered
                ClearAuthCookies();
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            // 3. Check DB if user is still active
            var isActive = _context.Users
                .Any(u => u.UserId == userId && u.IsActive);

            if (!isActive)
            {
                // Blocked or invalid user
                ClearAuthCookies();
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            // 4. Cache Control (Security)
            // Prevent Back button access to protected pages
            context.HttpContext.Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate, max-age=0";
            context.HttpContext.Response.Headers["Pragma"] = "no-cache";
            context.HttpContext.Response.Headers["Expires"] = "0";

            base.OnActionExecuting(context);
        }

        private void ClearAuthCookies()
        {
            Response.Cookies.Delete("UserId");
            Response.Cookies.Delete("UserName");
            Response.Cookies.Delete("Role");
        }
    }
}
