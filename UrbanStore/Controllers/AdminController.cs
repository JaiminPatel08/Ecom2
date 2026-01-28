using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq; 
using System.Collections.Generic;

namespace UrbanStore.Controllers
{
    public class AdminController : BaseAdminController
    {
        private readonly UrbanStore.Data.IProductRepository _repo;
        private readonly IWebHostEnvironment _webHostEnvironment;

        private readonly UrbanStore.Data.UrbanStoreDbContext _context;

        public AdminController(UrbanStore.Data.IProductRepository repo, IWebHostEnvironment webHostEnvironment, UrbanStore.Data.UrbanStoreDbContext context)
        {
            _repo = repo;
            _webHostEnvironment = webHostEnvironment;
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            var stats = await _repo.GetDashboardStatsAsync();
            return View(stats);
        }

        public async Task<IActionResult> Products()
        {
            var products = await _repo.GetAdminProductsAsync();
            return View(products);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            await _repo.ToggleProductStatusAsync(id);
            return RedirectToAction(nameof(Products));
        }



        [HttpGet]
        public async Task<IActionResult> EditProduct(int id)
        {
            var product = await _repo.GetByIdAsync(id);
            if (product == null)
            {
                TempData["Error"] = "Product not found.";
                return RedirectToAction(nameof(Products));
            }

            var model = new UrbanStore.Models.ProductEditViewModel
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Price = product.Price,
                StockQuantity = product.Stock,
                Brand = product.Brand,
                CategoryId = product.CategoryId.GetValueOrDefault(),
                Description = product.Description,
                IsActive = product.IsActive,
                ExistingImages = product.Images.Select(i => new UrbanStore.Models.ProductImage
                {
                    ProductImageId = i.ProductImageId,
                    ProductId = i.ProductId,
                    ImageUrl = i.ImageUrl,
                    IsPrimary = i.IsPrimary
                }).ToList()
            };

            // Load Categories (Active Filters)
            var categories = await _repo.GetCategoriesAsync(); 
            // Note: If product has an inactive category, we might want to include it or force change.
            // For now, listing "Active" categories only means if current category is Inactive, it might show ID or fail selection.
            // Let's rely on GetCategoriesAsync returning Active ones. 
            // If current category is inactive, the dropdown might not show it selected or show blank.
            // Requirement says "No Category reassignment to inactive category", so listing Active is correct.
            
            ViewBag.Categories = categories;
            return View(model);
        }

/*
         [HttpPost] (End of commented block)
*/
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(UrbanStore.Models.ProductEditViewModel model)
        {
            // 1. Sanity Check
            var product = await _context.Products
                .Include(p => p.Images)
                .Include(p => p.Specifications)
                .FirstOrDefaultAsync(p => p.ProductId == model.ProductId);

            if (product == null)
            {
                return NotFound();
            }

            // 2. Category Validation (Must accept Active Categories only)
            bool isCategoryActive = false;
            var category = await _context.Categories.FindAsync(model.CategoryId);
            if (category != null && category.IsActive)
            {
                isCategoryActive = true;
            }

            if (!isCategoryActive)
            {
                ModelState.AddModelError("CategoryId", "Selected category is invalid or inactive.");
            }

            // 3. Image Validation (New Images)
            if (model.ImageFiles != null)
            {
                foreach (var file in model.ImageFiles)
                {
                    if (file.Length > 5 * 1024 * 1024) 
                    {
                        ModelState.AddModelError("ImageFiles", $"File {file.FileName} exceeds 5MB limit.");
                    }
                    if (!file.ContentType.StartsWith("image/"))
                    {
                        ModelState.AddModelError("ImageFiles", $"File {file.FileName} is not a valid image.");
                    }
                }
            }

            if (ModelState.IsValid)
            {
                // Update Fields
                product.ProductName = model.ProductName;
                product.Price = model.Price;
                product.Stock = model.StockQuantity;
                product.Brand = model.Brand;
                product.CategoryId = model.CategoryId;
                product.Description = model.Description;
                product.IsActive = model.IsActive;

                // Handle New Images
                if (model.ImageFiles != null && model.ImageFiles.Count > 0)
                {
                    string webRootPath = _webHostEnvironment.WebRootPath;
                    string uploadDir = System.IO.Path.Combine(webRootPath, "uploads", "products");

                    if (!System.IO.Directory.Exists(uploadDir))
                        System.IO.Directory.CreateDirectory(uploadDir);

                    bool isFirst = !product.Images.Any(); // If no existing images, first new one becomes Main

                    foreach (var file in model.ImageFiles)
                    {
                        if (file.Length > 0)
                        {
                            string extension = System.IO.Path.GetExtension(file.FileName);
                            string uniqueFileName = Guid.NewGuid().ToString() + extension;
                            string filePath = System.IO.Path.Combine(uploadDir, uniqueFileName);

                            using (var fileStream = new System.IO.FileStream(filePath, System.IO.FileMode.Create))
                            {
                                await file.CopyToAsync(fileStream);
                            }

                            string dbPath = "uploads/products/" + uniqueFileName;

                            // Handle MainImageUrl logic (legacy or simple display)
                            if (string.IsNullOrEmpty(product.MainImageUrl) || isFirst)
                            {
                                product.MainImageUrl = dbPath;
                                isFirst = false;
                            }

                            product.Images.Add(new UrbanStore.Data.Entities.ProductImageEntity
                            {
                                ImageUrl = dbPath,
                                IsPrimary = (product.MainImageUrl == dbPath)
                            });
                        }
                    }
                }
                
                // Note: Not handling Specs update in this phase as per prompts "Update product details". 
                // Specs logic is complex (Add/Edit/Delete). Assuming simple fields for now.

                await _context.SaveChangesAsync();
                TempData["Success"] = "Product updated successfully.";
                return RedirectToAction(nameof(Products));
            }

            // Reload for View
            model.ExistingImages = product.Images.Select(i => new UrbanStore.Models.ProductImage 
            {
               ProductImageId = i.ProductImageId,
               ProductId = i.ProductId,
               ImageUrl = i.ImageUrl,
               IsPrimary = i.IsPrimary
            }).ToList();
            var categories = await _repo.GetCategoriesAsync();
            ViewBag.Categories = categories;
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> CreateProduct()
        {
            var categories = await _repo.GetCategoriesAsync();
            ViewBag.Categories = categories;
            return View(new UrbanStore.Models.AddProductViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduct(UrbanStore.Models.AddProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _repo.GetCategoriesAsync(); // Keep using repo for read or context? User said context, but this is fine.
                return View(model);
            }

            // 🔒 HARD CHECK (DO NOT TRUST UI)
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.CategoryId == model.CategoryId && c.IsActive);

            if (category == null)
            {
                ModelState.AddModelError("", "Invalid or inactive category.");
                ViewBag.Categories = await _repo.GetCategoriesAsync();
                return View(model);
            }

            // Create Entity
            var product = new UrbanStore.Data.Entities.ProductEntity
            {
                ProductName = model.ProductName,
                Description = model.Description,
                Price = model.Price,
                Stock = model.StockQuantity,
                Brand = model.Brand,
                CategoryId = model.CategoryId,
                IsActive = model.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();   // 🔥 THIS MUST RUN to get ProductId

            // Image Upload Logic
            if (model.ImageFiles != null && model.ImageFiles.Count > 0)
            {
                bool isFirst = true;
                string webRootPath = _webHostEnvironment.WebRootPath;
                string uploadDir = System.IO.Path.Combine(webRootPath, "uploads", "products");

                if (!System.IO.Directory.Exists(uploadDir))
                    System.IO.Directory.CreateDirectory(uploadDir);

                foreach (var file in model.ImageFiles)
                {
                    if (file.Length > 0)
                    {
                        string extension = System.IO.Path.GetExtension(file.FileName);
                        string uniqueFileName = Guid.NewGuid().ToString() + extension;
                        string filePath = System.IO.Path.Combine(uploadDir, uniqueFileName);

                        using (var fileStream = new System.IO.FileStream(filePath, System.IO.FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }

                        string dbPath = "uploads/products/" + uniqueFileName;

                        _context.ProductImages.Add(new UrbanStore.Data.Entities.ProductImageEntity
                        {
                            ProductId = product.ProductId,
                            ImageUrl = dbPath,
                            IsPrimary = isFirst
                        });

                        // 🔥 CRITICAL FIX: Sync MainImageUrl
                        if (isFirst)
                        {
                            product.MainImageUrl = dbPath;
                            isFirst = false;
                        }
                    }
                }

                await _context.SaveChangesAsync();
            }

            // Specifications (Simplified Port)
            if (model.Specifications != null && model.Specifications.Count > 0)
            {
                 foreach(var spec in model.Specifications)
                 {
                     if (!string.IsNullOrWhiteSpace(spec.SpecKey) && !string.IsNullOrWhiteSpace(spec.SpecValue))
                     {
                         _context.ProductSpecifications.Add(new UrbanStore.Data.Entities.ProductSpecificationEntity
                         {
                             ProductId = product.ProductId,
                             SpecKey = spec.SpecKey,
                             SpecValue = spec.SpecValue,
                             DisplayOrder = 0
                         });
                     }
                 }
                 await _context.SaveChangesAsync();
            }

            TempData["Success"] = "Product added successfully";
            return RedirectToAction(nameof(Products)); // 🔥 PRG pattern
        }

        public IActionResult Orders()
        {
            return View();
        }

        public async Task<IActionResult> Users()
        {
            var users = await _context.Users
                .OrderByDescending(u => u.CreatedAt)
                .Select(u => new UrbanStore.Models.AdminUserViewModel
                {
                    UserId = u.UserId,
                    UserName = u.FullName,
                    Email = u.Email,
                    Phone = u.Phone,
                    Role = u.Role,
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt,
                    LastLoginAt = u.LastLoginAt
                })
                .ToListAsync();

            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserStatus(int userId, bool isActive)
        {
            // 1. Prevent Admin from blocking themselves
            if (int.TryParse(Request.Cookies["UserId"], out int currentAdminId))
            {
                if (currentAdminId == userId)
                {
                    TempData["Error"] = "You cannot block your own account.";
                    return RedirectToAction(nameof(Users));
                }
            }

            // 2. Find User
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction(nameof(Users));
            }

            // 3. Update Status
            user.IsActive = isActive;
            await _context.SaveChangesAsync();

            // 4. Feedback
            string status = isActive ? "activated" : "blocked";
            TempData["Success"] = $"User {user.Email} has been {status}.";

            return RedirectToAction(nameof(Users));
        }

        // STEP 3: View User Orders
        public async Task<IActionResult> UserOrders(int userId)
        {
            var orders = await _context.Orders
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new UrbanStore.Models.AdminUserOrderViewModel
                {
                    OrderId = o.OrderId,
                    OrderDate = o.CreatedAt, // Mapped correctly
                    TotalAmount = o.TotalAmount,
                    OrderStatus = o.OrderStatus
                })
                .ToListAsync();

            ViewBag.UserId = userId; // To assist navigation back or breadcrumbs
            
            // Optional: Get User Name for display
            var user = await _context.Users.FindAsync(userId);
            ViewBag.UserName = user?.FullName ?? "Unknown User";

            return View(orders);
        }

        // STEP 3.2: View Order Details
        public async Task<IActionResult> OrderDetails(int orderId)
        {
            // 1. Fetch Order Items
            var items = await _context.OrderItems
                .Where(oi => oi.OrderId == orderId)
                .Include(oi => oi.Product)
                .Select(oi => new UrbanStore.Models.AdminOrderItemViewModel
                {
                    ProductName = oi.Product.ProductName,
                    Quantity = oi.Quantity,
                    Price = oi.Price,
                    SubTotal = oi.Quantity * oi.Price
                })
                .ToListAsync();

            // 2. Fetch Order Info (for header)
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return NotFound();

            // 3. Fetch Delivery Address
            // Logic: Get address for this user where IsDefault = true
            // In a real app, Order should save Snapshot of Address. 
            // For this phase, we fetch current default address as per prompt.
            var addressEntity = await _context.UserAddresses
                .FirstOrDefaultAsync(a => a.UserId == order.UserId && a.IsDefault);

            var addressModel = addressEntity != null ? new UrbanStore.Models.AdminUserAddressViewModel
            {
                AddressLine = addressEntity.AddressLine,
                City = addressEntity.City,
                Pincode = addressEntity.Pincode
            } : null;

            // Pass data to View using ViewBag or a Composite ViewModel
            ViewBag.Order = order;
            ViewBag.Address = addressModel;

            return View(items);
        }
        // STEP A2: Categories (Read-Only List)
        public async Task<IActionResult> Categories()
        {
            var categories = await _context.Categories
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return View(categories);
        }

        // STEP A3: Add Category (GET)
        [HttpGet]
        public IActionResult AddCategory()
        {
            return View();
        }

        // STEP A3: Add Category (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCategory(UrbanStore.Models.CategoryCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Server-side validation: Check for duplicates (case-insensitive)
                bool exists = await _context.Categories
                    .AnyAsync(c => c.CategoryName.ToLower() == model.CategoryName.ToLower());

                if (exists)
                {
                    ModelState.AddModelError("CategoryName", "Category already exists");
                    return View(model);
                }

                // Insert logic
                var category = new UrbanStore.Data.Entities.CategoryEntity
                {
                    CategoryName = model.CategoryName,
                    IsActive = true, // New categories always active
                    CreatedAt = DateTime.UtcNow
                };

                _context.Categories.Add(category);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Category added successfully!";
                return RedirectToAction(nameof(Categories));
            }

            return View(model);
        }

        // STEP A4: Edit Category (GET)
        [HttpGet]
        public async Task<IActionResult> EditCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            var model = new UrbanStore.Models.CategoryEditViewModel
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                IsActive = category.IsActive
            };

            return View(model);
        }

        // STEP A4: Edit Category (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCategory(UrbanStore.Models.CategoryEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                var category = await _context.Categories.FindAsync(model.CategoryId);
                if (category == null)
                {
                    return NotFound();
                }

                // Important validation: Check duplicate name (excluding self)
                bool exists = await _context.Categories
                    .AnyAsync(c => c.CategoryName.ToLower() == model.CategoryName.ToLower() && c.CategoryId != model.CategoryId);

                if (exists)
                {
                    ModelState.AddModelError("CategoryName", "Category name already exists");
                    return View(model);
                }

                // Edit logic
                category.CategoryName = model.CategoryName;
                category.IsActive = model.IsActive;
                
                // Save
                await _context.SaveChangesAsync();

                TempData["Success"] = "Category updated successfully!";
                return RedirectToAction(nameof(Categories));
            }

            return View(model);
        }

        // STEP A5: Activate / Deactivate Category
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleCategoryStatus(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                TempData["Error"] = "Category not found.";
                return RedirectToAction(nameof(Categories));
            }

            // Soft control, no deletion
            category.IsActive = !category.IsActive;
            await _context.SaveChangesAsync();

            string status = category.IsActive ? "activated" : "deactivated";
            TempData["Success"] = $"Category '{category.CategoryName}' has been {status}.";

            return RedirectToAction(nameof(Categories));
        }

    }
}
