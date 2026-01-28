using Microsoft.AspNetCore.Mvc;
using UrbanStore.Models;

namespace UrbanStore.Controllers
{
    public class ProductController : Controller
    {
        private readonly Data.IProductRepository _repo;

        public ProductController(Data.IProductRepository repo)
        {
            _repo = repo;
        }

        public async Task<IActionResult> Index(int? categoryId)
        {
            // DEBUG LOGGING START
            Console.WriteLine($"[ProductController] Index accessed. CategoryId: {categoryId}");
            var products = await _repo.GetAllAsync(categoryId);
            Console.WriteLine($"[ProductController] Retrieved {products.Count} products.");
            // DEBUG LOGGING END

            var categories = await _repo.GetCategoriesAsync();

            var viewModel = new ShopViewModel
            {
                Products = products,
                Categories = categories,
                SelectedCategoryId = categoryId
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _repo.GetByIdAsync(id);
            
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}
