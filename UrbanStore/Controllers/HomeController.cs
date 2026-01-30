using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Added for EF Core
using UrbanStore.Models;
using UrbanStore.Data;
using UrbanStore.Data.Entities; // Added for Entities

namespace UrbanStore.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly UrbanStoreDbContext _context; // Changed to DbContext

    public HomeController(ILogger<HomeController> logger, UrbanStoreDbContext context) // Inject DbContext
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        Console.WriteLine("✅ HOME PAGE HIT");
        Console.WriteLine($"UserRole = {Request.Cookies["Role"]}");

        // 1. Fetch Weekly Best Sellers (Business Rule: Active Entry + Active Product + Active Category + Date Range)
        var today = DateTime.UtcNow.Date;
        
        var bestSellers = await _context.WeeklyBestSellers
            .Include(w => w.Product)
            .ThenInclude(p => p.Category)
            .Include(w => w.Product)
            .ThenInclude(p => p.Images)
            .Where(w => w.IsActive 
                     && w.StartDate <= today 
                     && w.EndDate >= today
                     && w.Product.IsActive 
                     && w.Product.Category != null
                     && w.Product.Category.IsActive)
            .OrderByDescending(w => w.CreatedAt)
            .Select(w => w.Product)
            .ToListAsync();

        // 2. Map to ViewModels
        var viewModel = bestSellers.Select(p => new UrbanStore.Models.Product
        {
            ProductId = p.ProductId,
            ProductName = p.ProductName,
            Price = p.Price,
            Stock = p.Stock, // Ensure Stock is passed
            MainImageUrl = GetMainImage(p), 
            Category = new UrbanStore.Models.Category { CategoryName = p.Category.CategoryName }
        }).ToList();

        return View(viewModel);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public async Task<IActionResult> Shop(string? category, string? sort, string? search)
    {
        // 1. Base Query: Active Products + Active Categories
        var query = _context.Products
            .Include(p => p.Category)
            .Include(p => p.Images)
            .Where(p => p.IsActive && p.Category != null && p.Category.IsActive);

        // 2. Filter by Category Name (if provided)
        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(p => p.Category.CategoryName == category);
        }

        // 3. Filter by Search (if provided)
        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(p => p.ProductName.Contains(search) || p.Description.Contains(search));
        }

        // 4. Sorting
        query = sort switch
        {
            "price_asc" => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            _ => query.OrderByDescending(p => p.CreatedAt)
        };

        var products = await query.ToListAsync();

        // 5. Map
        var viewModel = products.Select(p => new UrbanStore.Models.Product
        {
            ProductId = p.ProductId,
            ProductName = p.ProductName,
            Price = p.Price,
            MainImageUrl = GetMainImage(p),
            Brand = p.Brand,
            Category = new UrbanStore.Models.Category
            {
                CategoryId = p.Category.CategoryId,
                CategoryName = p.Category.CategoryName
            }
        }).ToList();

        // Pass active categories for sidebar filter
        ViewBag.Categories = await _context.Categories
            .Where(c => c.IsActive)
            .OrderBy(c => c.CategoryName)
            .ToListAsync();

        ViewBag.CurrentCategory = category;
        ViewBag.CurrentSort = sort;
        ViewBag.CurrentSearch = search;

        return View(viewModel);
    }

    // Helper for consistent image resolution
    private string GetMainImage(ProductEntity p)
    {
        if (p.Images != null && p.Images.Any(i => i.IsPrimary))
            return p.Images.First(i => i.IsPrimary).ImageUrl;

        if (p.Images != null && p.Images.Any())
            return p.Images.First().ImageUrl;

        return !string.IsNullOrEmpty(p.MainImageUrl) ? p.MainImageUrl : "images/defaults/no-image.png";
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
