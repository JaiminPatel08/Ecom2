using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrbanStore.Data;
using UrbanStore.Data.Entities;
using System.Linq;
using System.Threading.Tasks;

namespace UrbanStore.Controllers
{
    public class ProductController : BaseUserController
    {
        private readonly UrbanStoreDbContext _context;

        public ProductController(UrbanStoreDbContext context) : base(context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("Shop", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            // 🧠 CORE LOGIC: Strict Backend Validation
            // We do NOT trust that the user clicked a link. They might have typed the URL.
            // We check:
            // 1. Product exists
            // 2. Product IsActive
            // 3. Category IsActive (Crucial!)

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Include(p => p.Specifications)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            // Validation 1: Existence
            if (product == null)
            {
                return NotFound();
            }

            // Validation 2 & 3: Active Status
            // If product is inactive OR category is inactive -> 404 or Redirect
            bool isProductActive = product.IsActive;
            bool isCategoryActive = product.Category != null && product.Category.IsActive;

            if (!isProductActive || !isCategoryActive)
            {
                return NotFound(); // Or RedirectToAction("Shop", "Home");
            }

            // Map to ViewModel
            var model = new UrbanStore.Models.Product
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Price = product.Price,
                Description = product.Description,
                Stock = product.Stock,
                Brand = product.Brand,
                MainImageUrl = GetMainImage(product),
                Category = new UrbanStore.Models.Category 
                { 
                    CategoryId = product.Category.CategoryId, 
                    CategoryName = product.Category.CategoryName 
                },
                Images = product.Images.Select(i => new UrbanStore.Models.ProductImage 
                {
                    ImageUrl = i.ImageUrl,
                    IsPrimary = i.IsPrimary
                }).ToList(),
                Specifications = product.Specifications.OrderBy(s => s.DisplayOrder).Select(s => new UrbanStore.Models.ProductSpecification
                {
                    SpecKey = s.SpecKey,
                    SpecValue = s.SpecValue
                }).ToList()
            };

            return View(model);
        }

        // Helper for consistent image resolution (Duplicate logic from Home, ideally moved to Service/Extension)
        private string GetMainImage(UrbanStore.Data.Entities.ProductEntity p)
        {
            if (p.Images != null && p.Images.Any(i => i.IsPrimary))
                return p.Images.First(i => i.IsPrimary).ImageUrl;
            
            if (p.Images != null && p.Images.Any())
                return p.Images.First().ImageUrl;

            return !string.IsNullOrEmpty(p.MainImageUrl) ? p.MainImageUrl : "images/defaults/no-image.png";
        }
    }
}
