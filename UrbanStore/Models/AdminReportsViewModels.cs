using System;

namespace UrbanStore.Models
{
    public class TopSellingProductViewModel
    {
        public string ProductName { get; set; } = string.Empty;
        public int TotalSold { get; set; }
    }

    public class CategoryProductSummaryViewModel
    {
        public string CategoryName { get; set; } = string.Empty;
        public int TotalProducts { get; set; }
        public int ActiveProducts { get; set; }
    }
}
