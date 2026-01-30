using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrbanStore.Data;
using UrbanStore.Data.Entities;
using UrbanStore.Models;
using Newtonsoft.Json;

namespace UrbanStore.Controllers
{
    public class CheckoutController : BaseUserController
    {
        private readonly UrbanStoreDbContext _context;
        private const string CART_SESSION_KEY = "Cart";

        public CheckoutController(UrbanStoreDbContext context) : base(context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // 🔐 Authorization Rule: Must be logged in
            // BaseUserController handles the redirect, but safe generic check:
            if (!int.TryParse(Request.Cookies["UserId"], out int userId))
            {
                return RedirectToAction("Login", "Account");
            }

            // 1. Get User Addresses
            var addresses = await _context.UserAddresses
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.IsDefault) // Default first
                .ThenByDescending(a => a.CreatedAt)   // Then latest
                .ToListAsync();

            // 2. Validate Cart (Strict Rule)
            var cart = GetCartFromSession();
            if (cart == null || !cart.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            // 🧪 Re-Check Active Status of Cart Items (Paranoia Check)
            // Even if we checked in Cart, check again before money logic.
            foreach (var item in cart.ToList())
            {
                var isValid = await _context.Products.AnyAsync(p => p.ProductId == item.ProductId && p.IsActive && p.Stock > 0);
                if (!isValid)
                {
                    TempData["Error"] = $"Item '{item.ProductName}' is no longer available.";
                    // Remove bad item
                    cart.Remove(item);
                    SaveCartToSession(cart);
                }
            }

            if (!cart.Any()) return RedirectToAction("Index", "Cart");

            var model = new CheckoutViewModel
            {
                SavedAddresses = addresses,
                CartItems = cart,
                NewAddress = new AddressFormModel() // Empty form
            };

            return View(model);
        }

        [HttpPost]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveAddress([Bind(Prefix = "NewAddress")] AddressFormModel model)
        {
            if (!int.TryParse(Request.Cookies["UserId"], out int userId)) return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                // DEBUG LOGGING
                foreach (var state in ModelState)
                {
                    foreach (var error in state.Value.Errors)
                    {
                        Console.WriteLine($"[CHECKOUT-VALIDATION-ERROR] Key: {state.Key}, Error: {error.ErrorMessage}");
                    }
                }

                var addresses = await _context.UserAddresses.Where(a => a.UserId == userId).OrderByDescending(a => a.IsDefault).ToListAsync();
                var cart = GetCartFromSession();
                return View("Index", new CheckoutViewModel { SavedAddresses = addresses, CartItems = cart, NewAddress = model });
            }

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                // 1. Address Logic
                var existingDefaults = await _context.UserAddresses.Where(a => a.UserId == userId && a.IsDefault).ToListAsync();
                foreach (var addr in existingDefaults) addr.IsDefault = false;
                _context.UserAddresses.UpdateRange(existingDefaults);

                var newAddress = new UserAddressEntity
                {
                    UserId = userId,
                    Name = model.Name,
                    Phone = model.Phone,
                    Email = model.Email,
                    AddressLine = model.AddressLine,
                    City = model.City,
                    Pincode = model.Pincode,
                    IsDefault = true,
                    CreatedAt = DateTime.UtcNow
                };
                _context.UserAddresses.Add(newAddress);
                await _context.SaveChangesAsync(); // Generates ID

                // 2. Order Logic (Same Transaction)
                int orderId = await PlaceOrderLogic(userId, newAddress.AddressId);
                
                await transaction.CommitAsync();

                // 3. Cleanup
                HttpContext.Session.Remove(CART_SESSION_KEY);
                return RedirectToAction("Confirmation", "Order", new { id = orderId });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"[CHECKOUT-ERROR] SaveAddress Failed: {ex.Message}");
                Console.WriteLine($"[CHECKOUT-ERROR] StackTrace: {ex.StackTrace}");
                TempData["Error"] = $"Order Failed: {ex.Message}";
                // Reload view data if needed, or redirect
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> SelectAddress(int addressId)
        {
             if (!int.TryParse(Request.Cookies["UserId"], out int userId)) return RedirectToAction("Login", "Account");

             using var transaction = _context.Database.BeginTransaction();
             try
             {
                 // 1. Address Logic
                 var addresses = await _context.UserAddresses.Where(a => a.UserId == userId).ToListAsync();
                 var target = addresses.FirstOrDefault(a => a.AddressId == addressId);

                 if (target == null) throw new Exception("Invalid address selected.");

                 foreach(var a in addresses) a.IsDefault = false;
                 target.IsDefault = true;
                 _context.UserAddresses.UpdateRange(addresses);
                 await _context.SaveChangesAsync();

                 // 2. Order Logic (Same Transaction)
                 int orderId = await PlaceOrderLogic(userId, addressId);

                 await transaction.CommitAsync();

                 // 3. Cleanup
                 HttpContext.Session.Remove(CART_SESSION_KEY);
                 return RedirectToAction("Confirmation", "Order", new { id = orderId });
             }
             catch (Exception ex)
             {
                 await transaction.RollbackAsync();
                 Console.WriteLine($"[CHECKOUT-ERROR] SelectAddress Failed: {ex.Message}");
                 Console.WriteLine($"[CHECKOUT-ERROR] StackTrace: {ex.StackTrace}");
                 TempData["Error"] = $"Order Failed: {ex.Message}";
                 return RedirectToAction("Index");
             }
        }

        // Core Order Placement Logic (Must be called inside active transaction)
        private async Task<int> PlaceOrderLogic(int userId, int addressId)
        {
            var cart = GetCartFromSession();
            if (cart == null || !cart.Any()) throw new Exception("Cart is empty.");

            // A. Stock Validation & Locking
            var productIds = cart.Select(c => c.ProductId).ToList();
            var dbProducts = await _context.Products
                .Where(p => productIds.Contains(p.ProductId))
                .ToListAsync(); // In a real high-concurrency app, hints like query hints (UPDLOCK) might be needed, but Transaction serializes effectively here or throws.

            foreach (var item in cart)
            {
                var product = dbProducts.FirstOrDefault(p => p.ProductId == item.ProductId);
                if (product == null || !product.IsActive) throw new Exception($"Product '{item.ProductName}' is unavailable.");
                if (product.Stock < item.Quantity) throw new Exception($"Insufficient stock for '{item.ProductName}'.");
                
                // Update Price to DB Price (Immutability)
                item.Price = product.Price;
            }

            // B. Create Order Header
                var cartTotal = cart.Sum(i => i.Price * i.Quantity);
                
                var order = new OrderEntity
                {
                    UserId = userId,
                    AddressId = addressId,
                    OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}-{new Random().Next(1000, 9999)}",
                    OrderStatus = "Placed",
                    PaymentStatus = "Pending",
                    Subtotal = cartTotal,
                    TaxAmount = 0,
                    ShippingAmount = 0,
                    TotalAmount = cartTotal,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = null
                };

                _context.Orders.Add(order);
                
                try 
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException ex)
                {
                    Console.WriteLine("❌ ORDER SAVE FAILED");
                    Console.WriteLine(ex.InnerException?.Message);
                    throw;
                }

            // C. Items & Stock Deduction
            foreach (var item in cart)
            {
                var product = dbProducts.First(p => p.ProductId == item.ProductId);
                _context.OrderItems.Add(new OrderItemEntity
                {
                    OrderId = order.OrderId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Price
                });
                
                // Deduct Stock
                product.Stock -= item.Quantity;
            }
            await _context.SaveChangesAsync();

            return order.OrderId;
        }

        // Helper
        private List<CartItem> GetCartFromSession()
        {
            var sessionData = HttpContext.Session.GetString(CART_SESSION_KEY);
            return string.IsNullOrEmpty(sessionData) 
                ? new List<CartItem>() 
                : JsonConvert.DeserializeObject<List<CartItem>>(sessionData) ?? new List<CartItem>();
        }

        private void SaveCartToSession(List<CartItem> cart)
        {
             HttpContext.Session.SetString(CART_SESSION_KEY, JsonConvert.SerializeObject(cart));
        }
    }
}
