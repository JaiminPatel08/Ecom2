using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using UrbanStore.Models;
using UrbanStore.Data;

namespace UrbanStore.Controllers
{
    public class CartController : BaseUserController
    {
        private readonly UrbanStore.Data.IProductRepository _repo;

        public CartController(UrbanStore.Data.IProductRepository repo, UrbanStore.Data.UrbanStoreDbContext context) : base(context)
        {
            _repo = repo;
        }

        // GET: /Cart
        public async Task<IActionResult> Index()
        {
            var cart = GetCartFromCookie();
            var itemsToRemove = new List<CartItem>();
            bool cartModified = false;

            // Validate status of each item
            foreach (var item in cart.ToList())
            {
                var product = await _repo.GetByIdAsync(item.ProductId);
                
                // If product deleted OR Inactive
                if (product == null || !product.IsActive)
                {
                    itemsToRemove.Add(item);
                    cart.Remove(item);
                    cartModified = true;
                }
                else
                {
                    // Optional: Update Price/Name if changed in DB?
                    // item.Price = product.Price;
                }
            }

            if (cartModified)
            {
                SaveCartToCookie(cart);
                
                if (itemsToRemove.Count > 0)
                {
                    var names = string.Join(", ", itemsToRemove.Select(i => i.Name));
                    TempData["Warning"] = $"Some items were removed because they are no longer available: {names}";
                }
            }

            return View(cart);
        }

        // POST: /Cart/Add
        // POST: /Cart/Add
        public IActionResult Add(int id, string name, decimal price, string image, int quantity = 1)
        {
            var cart = GetCartFromCookie();
            var existingItem = cart.FirstOrDefault(c => c.ProductId == id);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = id,
                    Name = name,
                    Price = price,
                    Quantity = quantity,
                    ImagePath = image // Store the image path passed from the view
                });
            }

            SaveCartToCookie(cart);
            return RedirectToAction("Index");
        }

        // GET: /Cart/Remove/{id}
        public IActionResult Remove(int id)
        {
            var cart = GetCartFromCookie();
            var itemToRemove = cart.FirstOrDefault(c => c.ProductId == id);

            if (itemToRemove != null)
            {
                cart.Remove(itemToRemove);
                SaveCartToCookie(cart);
            }

            return RedirectToAction("Index");
        }

        // POST: /Cart/UpdateQuantity
        [HttpPost]
        public IActionResult UpdateQuantity(int id, int quantity)
        {
            var cart = GetCartFromCookie();
            var item = cart.FirstOrDefault(c => c.ProductId == id);

            if (item != null)
            {
                if (quantity > 0)
                {
                    item.Quantity = quantity;
                }
                else
                {
                    cart.Remove(item);
                }
                SaveCartToCookie(cart);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            var cart = GetCartFromCookie();
            if (!cart.Any())
            {
                return RedirectToAction("Index");
            }

            var itemsToRemove = new List<CartItem>();
            bool cartModified = false;

            // Re-validate before placing order
            foreach (var item in cart.ToList())
            {
                var product = await _repo.GetByIdAsync(item.ProductId);
                if (product == null || !product.IsActive)
                {
                    itemsToRemove.Add(item);
                    cart.Remove(item);
                    cartModified = true;
                }
            }

            if (cartModified)
            {
                SaveCartToCookie(cart);
                var names = string.Join(", ", itemsToRemove.Select(i => i.Name));
                TempData["Warning"] = $"Order failed. The following items are no longer available: {names}";
                return RedirectToAction("Index");
            }

            // Order Logic Here (Skipped for now, just clearing cart)
            // ... Place Order ...

            Response.Cookies.Delete("Cart");
            Response.Cookies.Delete("CartCount");
            
            // Simulating Success
            return Content("Order Place Successfully! (Checkout Logic Placeholder)"); 
        }

        private List<CartItem> GetCartFromCookie()
        {
            var cartJson = Request.Cookies["Cart"];
            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<CartItem>();
            }

            try
            {
                return JsonConvert.DeserializeObject<List<CartItem>>(cartJson) ?? new List<CartItem>();
            }
            catch
            {
                return new List<CartItem>();
            }
        }

        private void SaveCartToCookie(List<CartItem> cart)
        {
            var cartJson = JsonConvert.SerializeObject(cart);
            var options = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(7),
                HttpOnly = true,
                IsEssential = true
            };
            Response.Cookies.Append("Cart", cartJson, options);
            
            // Also update count immediately for client-side if needed, 
            // but we rely on server-side rendering for the header badge.
            Response.Cookies.Append("CartCount", cart.Sum(c => c.Quantity).ToString(), options);
        }
    }
}
