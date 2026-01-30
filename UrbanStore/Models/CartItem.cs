using System;

namespace UrbanStore.Models
{
    // Snapshot Data Model for Session Cart
    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        
        // Calculated property for logic convenience
        public decimal Total => Price * Quantity;
    }
}
