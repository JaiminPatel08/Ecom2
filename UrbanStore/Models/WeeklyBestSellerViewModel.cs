using System;
using System.ComponentModel.DataAnnotations;

namespace UrbanStore.Models
{
    public class WeeklyBestSellerListViewModel
    {
        public int WeeklyBestSellerId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        public string StatusBadgeClass => IsActive ? "bg-success" : "bg-secondary";
        public string StatusText => IsActive ? "Active" : "Inactive";
    }

    public class AddWeeklyBestSellerViewModel
    {
        [Required(ErrorMessage = "Please select a product")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Start Date is required")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; } = DateTime.UtcNow.Date;

        [Required(ErrorMessage = "End Date is required")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; } = DateTime.UtcNow.AddDays(7).Date;

        // For Dropdown
        public List<ProductSelectViewModel> AvailableProducts { get; set; } = new List<ProductSelectViewModel>();
    }

    public class ProductSelectViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}
