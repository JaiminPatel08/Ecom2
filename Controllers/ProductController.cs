using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using UrbanStore.Models;
using UrbanStore.Data;

namespace UrbanStore.Controllers
{
    public class ProductController : Controller
    {
        private static readonly List<Product> _fallbackProducts = new List<Product>
        {
            new Product
            {
                Id = 1,
                Name = "Wireless Headphones X1",
                Price = 199.00m,
                Stock = 15,
                ImagePath = "headphones-x1.png",
                Images = new List<string> { "headphones-x1.png" },
                Description = "Immerse yourself in pure sound with our Premium Wireless Headphones.",
                Category = "Audio"
            },
            new Product
            {
                Id = 2,
                Name = "Smart Watch Series 7",
                Price = 299.00m,
                Stock = 8,
                ImagePath = "smartwatch.png",
                Images = new List<string> { "smartwatch_side.png", "smartwatch_back.png" },
                Description = "Track your fitness goals with precision.",
                Category = "Wearables"
            }
        };

        private readonly IProductRepository? _repo;

        // Parameterless ctor preserved for safety; DI will use the other ctor when repository is registered.
        public ProductController() { }

        public ProductController(IProductRepository repo)
        {
            _repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            if (_repo != null)
            {
                var products = await _repo.GetAllAsync();
                return View(products);
            }

            return View(_fallbackProducts);
        }

        public async Task<IActionResult> Details(int id)
        {
            if (_repo != null)
            {
                var product = await _repo.GetByIdAsync(id);
                if (product == null) return NotFound();
                return View(product);
            }

            var p = _fallbackProducts.Find(x => x.Id == id);
            if (p == null) return NotFound();
            return View(p);
        }
    }
}