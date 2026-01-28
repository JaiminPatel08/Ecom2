using System.Collections.Generic;
using System.Threading.Tasks;
using UrbanStore.Models;

namespace UrbanStore.Data
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync(int? categoryId = null);
        Task<Product?> GetByIdAsync(int id);
        Task<List<Category>> GetCategoriesAsync();
        Task AddAsync(Product product);
        
        // Admin Features
        Task<DashboardViewModel> GetDashboardStatsAsync();
        Task<List<Product>> GetAdminProductsAsync();
        Task ToggleProductStatusAsync(int productId);
        
        // Features
        Task<List<Product>> GetBestSellersAsync(int count);
    }
}