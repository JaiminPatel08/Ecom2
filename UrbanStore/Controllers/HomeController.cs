using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using UrbanStore.Models;
using UrbanStore.Data; // Added

namespace UrbanStore.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IProductRepository _repo; // Added

    public HomeController(ILogger<HomeController> logger, IProductRepository repo)
    {
        _logger = logger;
        _repo = repo;
    }

    public async Task<IActionResult> Index()
    {
        Console.WriteLine("✅ HOME PAGE HIT");
        Console.WriteLine($"UserRole = {Request.Cookies["Role"]}");

        // Fetch Dynamic Best Sellers (Active Only)
        var bestSellers = await _repo.GetBestSellersAsync(4);
        
        return View(bestSellers);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Shop()
    {
        return RedirectToAction("Index", "Product");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
