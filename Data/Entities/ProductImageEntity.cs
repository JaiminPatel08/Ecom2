using System;

namespace UrbanStore.Data.Entities
{
    public class ProductImageEntity
    {
        public int ProductImageId { get; set; }
        public int ProductId { get; set; }
        public string ImageUrl { get; set; } = null!;
        public bool IsPrimary { get; set; }

        public ProductEntity? Product { get; set; }
    }
}