namespace UrbanStore.Models
{
    public class DashboardViewModel
    {
        public int TotalProducts { get; set; }
        public int ActiveProducts { get; set; }
        public int InactiveProducts { get; set; }
        public int TotalCategories { get; set; }

        // Reports
        public List<TopSellingProductViewModel> TopSellingProducts { get; set; } = new List<TopSellingProductViewModel>();
        public List<CategoryProductSummaryViewModel> CategoryProductSummaries { get; set; } = new List<CategoryProductSummaryViewModel>();
    }
}
