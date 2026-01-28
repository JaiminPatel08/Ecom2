using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace UrbanStore.Models
{
    public class ProductEditViewModel : AddProductViewModel
    {
        [Required]
        public int ProductId { get; set; }

        // Existing Images (Read-Only)
        public List<ProductImage> ExistingImages { get; set; } = new List<ProductImage>();

        // We can optionally add a "ImagesToDelete" list later if needed
    }
}
