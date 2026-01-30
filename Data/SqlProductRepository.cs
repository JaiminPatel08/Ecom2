using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using UrbanStore.Models;

namespace UrbanStore.Data
{
    public class SqlProductRepository : IProductRepository
    {
        private readonly UrbanStoreDbContext _db;

        public SqlProductRepository(UrbanStoreDbContext db)
        {
            _db = db;
        }

        public async Task<List<Product>> GetAllAsync(int? categoryId = null)
        {
            Console.WriteLine($"[Repo] GetAllAsync called with CategoryId: {categoryId}");

            var query = _db.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Include(p => p.Specifications)
                .Where(p => p.IsActive && p.Category != null && p.Category.IsActive); // REQUIREMENT: Fetch ONLY if Product AND Category are Active

            // REQUIREMENT: Valid joins and Category filtering
            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            var list = await query
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            Console.WriteLine($"[Repo] Found {list.Count} active products");
            return list.Select(ToModel).ToList();
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            var list = await _db.Categories
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            return list.Select(c => new Category 
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                Description = c.Description,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt
            }).ToList();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            var ent = await _db.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Include(p => p.Specifications)
                .FirstOrDefaultAsync(p => p.ProductId == id && p.IsActive && p.Category != null && p.Category.IsActive); // Enforce Category Active
            return ent is null ? null : ToModel(ent);
        }

        private static Product ToModel(Data.Entities.ProductEntity e)
        {
            // Helper to clean/sanitize path
            string? CleanPath(string? path)
            {
                if (string.IsNullOrEmpty(path)) return null;
                // Normalize slashes
                path = path.Replace("\\", "/");
                // Remove 'wwwroot' if accidentally saved
                if (path.StartsWith("wwwroot/", StringComparison.OrdinalIgnoreCase)) 
                    path = path.Substring(8);
                // Remove leading slash if present (to ensure "images/..." format)
                if (path.StartsWith("/")) 
                    path = path.Substring(1);
                
                return path;
            }

            // Resolve Image Path
            // Priority: 1. IsPrimary form Images collection
            //           2. First from Images collection
            //           3. MainImageUrl property (legacy or direct)
            // Note: Admin Controller sets MainImageUrl AND adds to Images collection with IsPrimary=true.
            
            string? resolvedPath = null;
            
            // Try find primary image from collection
            var primaryImg = e.Images.FirstOrDefault(i => i.IsPrimary);
            if (primaryImg != null) 
            {
                resolvedPath = primaryImg.ImageUrl;
            }
            else
            {
                // Fallback to first image
                var firstImg = e.Images.FirstOrDefault();
                if (firstImg != null)
                {
                    resolvedPath = firstImg.ImageUrl;
                }
                else
                {
                    // Fallback to MainImageUrl property if collection empty but property set
                    resolvedPath = e.MainImageUrl;
                }
            }

            // Final sanitize and fallback default
            string finalImage = CleanPath(resolvedPath) ?? "images/defaults/no-image.png";

            return new Product
            {
                ProductId = e.ProductId,
                ProductName = e.ProductName,
                Price = e.Price,
                Stock = e.Stock,
                Brand = e.Brand,
                CategoryId = e.CategoryId,
                Description = e.Description,
                MainImageUrl = finalImage,
                IsActive = e.IsActive,
                CreatedAt = e.CreatedAt,
                
                // Map Category
                Category = e.Category == null ? null : new Category 
                { 
                    CategoryId = e.Category.CategoryId, 
                    CategoryName = e.Category.CategoryName,
                    Description = e.Category.Description,
                    IsActive = e.Category.IsActive,
                    CreatedAt = e.Category.CreatedAt
                },

                // Map Images
                Images = e.Images.Select(i => new ProductImage
                {
                    ProductImageId = i.ProductImageId,
                    ProductId = i.ProductId,
                    ImageUrl = i.ImageUrl,
                    IsPrimary = i.IsPrimary
                }).ToList(),

                // Map Specifications
                Specifications = e.Specifications.OrderBy(s => s.DisplayOrder).Select(s => new ProductSpecification
                {
                    SpecificationId = s.SpecificationId,
                    ProductId = s.ProductId,
                    SpecKey = s.SpecKey,
                    SpecValue = s.SpecValue,
                    DisplayOrder = s.DisplayOrder
                }).ToList()
            };
        }

        public async Task AddAsync(Product product)
        {
            var entity = new Data.Entities.ProductEntity
            {
                ProductName = product.ProductName,
                Price = product.Price,
                Stock = product.Stock,
                Brand = product.Brand,
                CategoryId = product.CategoryId,
                Description = product.Description,
                MainImageUrl = product.MainImageUrl,
                IsActive = product.IsActive,
                CreatedAt = DateTime.UtcNow,
                
                // Map Child Collections
                Images = product.Images.Select(i => new Data.Entities.ProductImageEntity
                {
                    ImageUrl = i.ImageUrl,
                    IsPrimary = i.IsPrimary
                }).ToList(),

                Specifications = product.Specifications.Select(s => new Data.Entities.ProductSpecificationEntity
                {
                    SpecKey = s.SpecKey,
                    SpecValue = s.SpecValue,
                    DisplayOrder = s.DisplayOrder
                }).ToList()
            };

            _db.Products.Add(entity);
            await _db.SaveChangesAsync();
        }

        public async Task<DashboardViewModel> GetDashboardStatsAsync()
        {
            return new DashboardViewModel
            {
                TotalProducts = await _db.Products.CountAsync(),
                ActiveProducts = await _db.Products.CountAsync(p => p.IsActive),
                InactiveProducts = await _db.Products.CountAsync(p => !p.IsActive),
                TotalCategories = await _db.Categories.CountAsync()
            };
        }

        public async Task<List<Product>> GetAdminProductsAsync()
        {
            // Fetch ALL products (Active and Inactive)
            var list = await _db.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Images)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            // Simplified mapping for list view
            return list.Select(p => new Product 
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                Price = p.Price,
                Stock = p.Stock,
                IsActive = p.IsActive,
                Category = p.Category == null ? null : new Category { CategoryName = p.Category.CategoryName },
                MainImageUrl = !string.IsNullOrEmpty(p.MainImageUrl) ? p.MainImageUrl 
                               : (p.Images.FirstOrDefault(i => i.IsPrimary)?.ImageUrl 
                                  ?? p.Images.FirstOrDefault()?.ImageUrl)
            }).ToList();
        }

        public async Task ToggleProductStatusAsync(int productId)
        {
            var product = await _db.Products.FindAsync(productId);
            if (product != null)
            {
                product.IsActive = !product.IsActive;
                await _db.SaveChangesAsync();
            }
        }

        public async Task<List<Product>> GetBestSellersAsync(int count)
        {
            // For now, simpler logic: Get latest 4 ACTIVE products as "Best Sellers"
            // In real app, join with OrderItems -> GroupBy ProductId -> OrderByDescending Sum(Quantity)
            
            var list = await _db.Products
                .AsNoTracking()
                .Where(p => p.IsActive && p.Category != null && p.Category.IsActive) // Enforce Category Active
                .OrderByDescending(p => p.CreatedAt) // Placeholder for "Best Selling"
                .Take(count)
                .Include(p => p.Category)
                .Include(p => p.Images)
                .ToListAsync();

            return list.Select(ToModel).ToList();
        }
    }
}