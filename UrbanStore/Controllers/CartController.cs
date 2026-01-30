using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrbanStore.Data;
using UrbanStore.Data.Entities;
using UrbanStore.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UrbanStore.Controllers
{
    public class CartController : BaseUserController
    {
        private readonly UrbanStoreDbContext _context;
        private const string CART_SESSION_KEY = "Cart";

        public CartController(UrbanStoreDbContext context) : base(context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var cart = GetCartFromSession();
            
            // 🧹 SECURITY: Auto-Cleanup Rule
            // Whenever cart is viewed, we verify items still exist and are active.
            // This prevents "Zombie Items" (items deleted/deactivated by admin while in user cart).
            // In a real app, you might warn the user. Here we silently clean for robust consistency.
            bool cartModified = false;
            var validatedCart = new List<CartItem>();

            foreach(var item in cart)
            {
                var product = _context.Products
                    .Include(p => p.Category)
                    .AsNoTracking()
                    .FirstOrDefault(p => p.ProductId == item.ProductId);

                if (product != null && product.IsActive && product.Category != null && product.Category.IsActive)
                {
                    // Item valid, keep it.
                    // Option: Update price/name if changed? 
                    // ideally logic: item.Price = product.Price; item.ProductName = product.ProductName;
                    // For "Snapshot" requirement we might keep old price, BUT "Order creation re-validates".
                    // Let's Refresh snapshot to be user-friendly so they see latest info.
                    item.Price = product.Price; 
                    item.ProductName = product.ProductName;
                    validatedCart.Add(item);
                }
                else
                {
                    cartModified = true; // Item removed
                }
            }

            if (cartModified)
            {
                SaveCartToSession(validatedCart);
                TempData["Warning"] = "Some items were removed from your cart because they are no longer available.";
            }
            else 
            {
                 // Even if not removing, we might have updated prices, so save.
                 SaveCartToSession(validatedCart);
            }

            return View(validatedCart);
        }

        [HttpPost]
        public async Task<IActionResult> Add(int productId, int quantity)
        {
            // 1. Authenticated User Check (Optional, per prompt "1. Check login")
            // If strictly enforcing login to create session:
            if (Request.Cookies["UserId"] == null)
            {
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Details", "Product", new { id = productId }) });
            }

            if (quantity < 1) quantity = 1;

            // 2. Validate From DB (Strict Security)
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.ProductId == productId);

            // 🚧 GATEKEEPER CHECKS
            if (product == null) return NotFound();
            if (!product.IsActive) return BadRequest("Product is not active.");
            if (product.Category == null || !product.Category.IsActive) return BadRequest("Category unavailable.");
            if (product.Stock <= 0) 
            {
                TempData["Error"] = "Sorry, this product is out of stock.";
                return RedirectToAction("Details", "Product", new { id = productId });
            }

            // 3. Get Cart
            var cart = GetCartFromSession();
            var existingItem = cart.FirstOrDefault(x => x.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                // 4. Create Snapshot using TRUSTED DB DATA
                cart.Add(new CartItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Price = product.Price, // 🔐 ALWAYS from DB
                    Quantity = quantity,
                    ImageUrl = GetMainImage(product) // 🖼️ Trusted Image Source
                });
            }

            // 5. Save Session
            SaveCartToSession(cart);

            TempData["Success"] = "Added to cart!";
            // return RedirectToAction("Index", "Product"); // Or back to where they came from
             return RedirectToAction("Index"); // Go to cart
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int productId, int quantity)
        {
            var cart = GetCartFromSession();
            var item = cart.FirstOrDefault(x => x.ProductId == productId);

            if (item != null)
            {
                if (quantity < 1) 
                {
                    cart.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
                SaveCartToSession(cart);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Remove(int productId)
        {
            var cart = GetCartFromSession();
            var item = cart.FirstOrDefault(x => x.ProductId == productId);
            
            if (item != null)
            {
                cart.Remove(item);
                SaveCartToSession(cart);
            }

            return RedirectToAction(nameof(Index));
        }

        // --- Helpers ---

        private List<CartItem> GetCartFromSession()
        {
            var sessionData = HttpContext.Session.GetString(CART_SESSION_KEY);
            return string.IsNullOrEmpty(sessionData) 
                ? new List<CartItem>() 
                : JsonConvert.DeserializeObject<List<CartItem>>(sessionData) ?? new List<CartItem>();
        }

        private void SaveCartToSession(List<CartItem> cart)
        {
            var json = JsonConvert.SerializeObject(cart);
            HttpContext.Session.SetString(CART_SESSION_KEY, json);
        }

        private string GetMainImage(Data.Entities.ProductEntity p)
        {
             if (p.Images != null && p.Images.Any(i => i.IsPrimary))
                return p.Images.First(i => i.IsPrimary).ImageUrl;
            
            if (p.Images != null && p.Images.Any())
                return p.Images.First().ImageUrl;

            return !string.IsNullOrEmpty(p.MainImageUrl) ? p.MainImageUrl : "images/defaults/no-image.png";
        }
    }
}
