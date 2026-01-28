using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace UrbanStore.Models
{
    public class AddProductViewModel
    {
        [Required(ErrorMessage = "Product Name is required")]
        [Display(Name = "Product Name")]
        public string ProductName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Stock Quantity is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative")]
        [Display(Name = "Stock Quantity")]
        public int StockQuantity { get; set; }

        public string? Brand { get; set; }

        [Required(ErrorMessage = "Category is required")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; } // Changed to non-nullable based on requirement

        public string? Description { get; set; }
        
        public bool IsActive { get; set; } = true;

        [Display(Name = "Product Images")]
        public List<IFormFile> ImageFiles { get; set; } = new List<IFormFile>();

        public List<ProductSpecification> Specifications { get; set; } = new List<ProductSpecification>();
    }
}
