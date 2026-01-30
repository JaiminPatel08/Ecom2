using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrbanStore.Data;
using UrbanStore.Data.Entities;
using UrbanStore.Models;
using Newtonsoft.Json;

namespace UrbanStore.Controllers
{
    public class OrderController : BaseUserController
    {
        private readonly UrbanStoreDbContext _context;
        private const string CART_SESSION_KEY = "Cart";

        public OrderController(UrbanStoreDbContext context) : base(context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(int addressId)
        {
            // 🔐 1. Authorization: Verify User
            if (!int.TryParse(Request.Cookies["UserId"], out int userId))
            {
                return RedirectToAction("Login", "Account");
            }
            
            // 🧠 2. Transaction Scope (Isolation)
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                // 🛒 3. Load & Validate Cart
                var cart = GetCartFromSession();
                if (cart == null || !cart.Any())
                {
                    return RedirectToAction("Index", "Cart");
                }

                // 📦 4. Verify Stock & Products (Concurrency Check)
                var productIds = cart.Select(c => c.ProductId).ToList();
                var dbProducts = await _context.Products
                    .Where(p => productIds.Contains(p.ProductId))
                    .ToListAsync();

                // Check for missing, inactive, or out-of-stock
                foreach(var item in cart)
                {
                    var product = dbProducts.FirstOrDefault(p => p.ProductId == item.ProductId);
                    
                    // Validation Rules
                    if (product == null || !product.IsActive)
                        throw new Exception($"Product '{item.ProductName}' is no longer available.");
                    
                    if (product.Stock < item.Quantity)
                        throw new Exception($"Product '{item.ProductName}' is out of stock (Requested: {item.Quantity}, Available: {product.Stock}).");
                        
                    // 💰 Price Immutability Rule: Update Cart Price to DB Price (Avoid UI spoofing)
                    item.Price = product.Price; 
                }

                // 🏠 5. Verify Address
                // Must belong to user. Prefer "IsDefault" but respect the passed ID if valid.
                var address = await _context.UserAddresses
                    .FirstOrDefaultAsync(a => a.AddressId == addressId && a.UserId == userId);
                    
                if (address == null)
                    throw new Exception("Invalid delivery address.");

                // 📝 6. Create Order Header
                decimal totalAmount = cart.Sum(i => i.Price * i.Quantity);
                
                var order = new OrderEntity
                {
                    UserId = userId,
                    AddressId = addressId,
                    TotalAmount = totalAmount,
                    OrderStatus = "Confirmed",
                    CreatedAt = DateTime.UtcNow
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync(); // Generates OrderId

                // 📄 7. Create Order Items & Deduct Stock
                foreach(var item in cart)
                {
                    var product = dbProducts.First(p => p.ProductId == item.ProductId);

                    // A. Create Item
                    var orderItem = new OrderItemEntity
                    {
                        OrderId = order.OrderId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Price = item.Price // Snapshot!
                    };
                    _context.OrderItems.Add(orderItem);

                    // B. Deduct Stock
                    product.Stock -= item.Quantity; // Concurrency handled by RowVersion if strictly used, or simple substraction here.
                    // EF Core will throw DbUpdateConcurrencyException if RowVersion mismatch on SaveChanges if configured.
                }

                await _context.SaveChangesAsync();
                
                // ✅ 8. Commit
                await transaction.CommitAsync();

                // 🧹 9. Cleanup
                HttpContext.Session.Remove(CART_SESSION_KEY);

                return RedirectToAction("Confirmation", new { id = order.OrderId });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                TempData["Error"] = $"Order Failed: {ex.Message}";
                return RedirectToAction("Index", "Checkout");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Confirmation(int id)
        {
            if (!int.TryParse(Request.Cookies["UserId"], out int userId)) return RedirectToAction("Login", "Account");

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Include(o => o.Address)
                .FirstOrDefaultAsync(o => o.OrderId == id && o.UserId == userId);

            if (order == null) return NotFound();

            return View(order);
        }

        private List<CartItem> GetCartFromSession()
        {
            var sessionData = HttpContext.Session.GetString(CART_SESSION_KEY);
            return string.IsNullOrEmpty(sessionData)
                ? new List<CartItem>()
                : JsonConvert.DeserializeObject<List<CartItem>>(sessionData) ?? new List<CartItem>();
        }
    }
}
