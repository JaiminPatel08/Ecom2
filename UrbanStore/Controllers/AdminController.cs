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
            // 1. Get Base Stats from Repository
            var stats = await _repo.GetDashboardStatsAsync();

            // 2. REPORT: Weekly Best Sellers (Sales Based)
            // Rules: Last 7 days, Confirmed Orders, Active Products Only
            var sevenDaysAgo = DateTime.UtcNow.Date.AddDays(-7);

            var topSelling = await _context.OrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.Product)
                .Where(oi => oi.Order.CreatedAt >= sevenDaysAgo 
                          && oi.Order.OrderStatus == "Confirmed"
                          && oi.Product.IsActive)
                .GroupBy(oi => oi.Product.ProductName)
                .Select(g => new UrbanStore.Models.TopSellingProductViewModel
                {
                    ProductName = g.Key,
                    TotalSold = g.Sum(oi => oi.Quantity)
                })
                .OrderByDescending(x => x.TotalSold)
                .Take(5)
                .ToListAsync();

            stats.TopSellingProducts = topSelling;

            // 3. REPORT: Category Product Summary
            // Rules: All Categories (Left Join), Count Total & Active Products
            var categorySummary = await _context.Categories
                .Select(c => new UrbanStore.Models.CategoryProductSummaryViewModel
                {
                    CategoryName = c.CategoryName,
                    TotalProducts = _context.Products.Count(p => p.CategoryId == c.CategoryId),
                    ActiveProducts = _context.Products.Count(p => p.CategoryId == c.CategoryId && p.IsActive)
                })
                .ToListAsync();

            stats.CategoryProductSummaries = categorySummary;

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
                product.UpdatedAt = DateTime.UtcNow;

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
            // FIX 3: Directly query Active categories as requested
            var categories = await _context.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            ViewBag.Categories = categories;
            return View(new UrbanStore.Models.AddProductViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduct(UrbanStore.Models.AddProductViewModel model)
        {
            Console.WriteLine("Create Product POST hit");

            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine($"Validation Error: {error.ErrorMessage}");
                }
                ViewBag.Categories = await _repo.GetCategoriesAsync(); 
                return View(model);
            }

            Console.WriteLine($"CategoryId = {model.CategoryId}");

            // 🔒 HARD CHECK (DO NOT TRUST UI)
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.CategoryId == model.CategoryId && c.IsActive);

            if (category == null)
            {
                Console.WriteLine("Invalid or inactive category.");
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
            Console.WriteLine($"Product saved with ID: {product.ProductId}");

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
                 // Filter empty specifications (Professional Fix)
                 var validSpecs = model.Specifications
                    .Where(s => !string.IsNullOrWhiteSpace(s.SpecKey) 
                             && !string.IsNullOrWhiteSpace(s.SpecValue))
                    .ToList();

                 foreach(var spec in validSpecs)
                 {
                      _context.ProductSpecifications.Add(new UrbanStore.Data.Entities.ProductSpecificationEntity
                      {
                          ProductId = product.ProductId,
                          SpecKey = spec.SpecKey,
                          SpecValue = spec.SpecValue, // Value is guaranteed not null by Where clause
                          DisplayOrder = 0 // spec.DisplayOrder
                      });
                 }
                 await _context.SaveChangesAsync();
            }

            TempData["Success"] = "Product added successfully";
            return RedirectToAction(nameof(Products)); // 🔥 PRG pattern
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
            if (int.TryParse(Request.Cookies["UserId"], out int currentAdminId))
            {
                if (currentAdminId == userId)
                {
                    TempData["Error"] = "You cannot block your own account.";
                    return RedirectToAction(nameof(Users));
                }
            }

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction(nameof(Users));
            }

            user.IsActive = isActive;
            await _context.SaveChangesAsync();

            string status = isActive ? "activated" : "blocked";
            TempData["Success"] = $"User {user.Email} has been {status}.";

            return RedirectToAction(nameof(Users));
        }

        public async Task<IActionResult> UserOrders(int userId)
        {
            var orders = await _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.User)
                .Include(o => o.Address)
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new UrbanStore.Models.AdminUserOrderViewModel
                {
                    OrderId = o.OrderId,
                    OrderDate = o.CreatedAt,
                    TotalAmount = o.TotalAmount,
                    OrderStatus = o.OrderStatus,
                    ShippingAddress = o.Address != null ? o.Address.AddressLine : "N/A",
                    ShippingCity = o.Address != null ? o.Address.City : "N/A"
                })
                .ToListAsync();

            ViewBag.UserId = userId;
            var user = await _context.Users.FindAsync(userId);
            ViewBag.UserName = user?.FullName ?? "Unknown User";
            ViewBag.UserEmail = user?.Email;
            ViewBag.UserPhone = user?.Phone;

            return View(orders);
        }

        public async Task<IActionResult> Orders()
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Address) // Include Address
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new UrbanStore.Models.AdminOrderListViewModel
                {
                    OrderId = o.OrderId,
                    CustomerName = o.User.FullName,
                    CustomerEmail = o.User.Email,
                    OrderDate = o.CreatedAt,
                    TotalAmount = o.TotalAmount,
                    Status = o.OrderStatus,
                    // If Address is null (legacy data), handle gracefully
                    City = o.Address != null ? o.Address.City : "N/A" 
                })
                .ToListAsync();

            return View(orders);
        }

        public async Task<IActionResult> OrderDetails(int id)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Address)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null) return NotFound();

            return View(order); 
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

        // ==========================================
        // WEEKLY BEST SELLERS (New Feature)
        // ==========================================

        public async Task<IActionResult> WeeklyBestSellers()
        {
            var list = await _context.WeeklyBestSellers
                .Include(w => w.Product)
                .ThenInclude(p => p.Category)
                .OrderByDescending(w => w.CreatedAt)
                .Select(w => new UrbanStore.Models.WeeklyBestSellerListViewModel
                {
                    WeeklyBestSellerId = w.WeeklyBestSellerId,
                    ProductName = w.Product.ProductName,
                    CategoryName = w.Product.Category.CategoryName,
                    StartDate = w.StartDate,
                    EndDate = w.EndDate,
                    IsActive = w.IsActive
                })
                .ToListAsync();

            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> AddWeeklyBestSeller()
        {
            var model = new UrbanStore.Models.AddWeeklyBestSellerViewModel();
            model.AvailableProducts = await GetActiveProductsForDropdown();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddWeeklyBestSeller(UrbanStore.Models.AddWeeklyBestSellerViewModel model)
        {
            if (model.EndDate < model.StartDate)
            {
                ModelState.AddModelError("EndDate", "End Date cannot be earlier than Start Date.");
            }

            if (ModelState.IsValid)
            {
                // 1. Check if product is active
                var product = await _context.Products
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(p => p.ProductId == model.ProductId);

                if (product == null || !product.IsActive || !(product.Category?.IsActive ?? false))
                {
                     ModelState.AddModelError("ProductId", "Selected product must be Active and belong to an Active Category.");
                }
                else
                {
                    // 2. Check for Overlap (Same Product, Overlapping Dates)
                    // Rule: (StartA <= EndB) and (EndA >= StartB)
                    bool overlaps = await _context.WeeklyBestSellers
                        .AnyAsync(w => w.ProductId == model.ProductId 
                                    && w.IsActive 
                                    && w.StartDate <= model.EndDate 
                                    && w.EndDate >= model.StartDate);
                    
                    if (overlaps)
                    {
                        ModelState.AddModelError("", "This product is already a Best Seller during the selected date range.");
                    }
                    else
                    {
                        // Save
                        var entity = new UrbanStore.Data.Entities.WeeklyBestSellerEntity
                        {
                            ProductId = model.ProductId,
                            StartDate = model.StartDate,
                            EndDate = model.EndDate,
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow
                        };

                        _context.WeeklyBestSellers.Add(entity);
                        await _context.SaveChangesAsync();

                        TempData["Success"] = "Weekly Best Seller added successfully!";
                        return RedirectToAction(nameof(WeeklyBestSellers));
                    }
                }
            }

            // Reload Dropdown on Error
            model.AvailableProducts = await GetActiveProductsForDropdown();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleWeeklyBestSellerStatus(int id)
        {
            var item = await _context.WeeklyBestSellers.FindAsync(id);
            if (item == null) return NotFound();

            item.IsActive = !item.IsActive;
            await _context.SaveChangesAsync();

            TempData["Success"] = item.IsActive ? "Activated" : "Deactivated";
            return RedirectToAction(nameof(WeeklyBestSellers));
        }

        private async Task<List<UrbanStore.Models.ProductSelectViewModel>> GetActiveProductsForDropdown()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive && p.Category.IsActive)
                .OrderBy(p => p.ProductName)
                .Select(p => new UrbanStore.Models.ProductSelectViewModel
                {
                     ProductId = p.ProductId,
                     ProductName = p.ProductName,
                     CategoryName = p.Category.CategoryName,
                     Price = p.Price
                })
                .ToListAsync();
        }

    }
}
