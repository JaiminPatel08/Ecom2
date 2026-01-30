using System;
using System.ComponentModel.DataAnnotations;

namespace UrbanStore.Data.Entities
{
    public class ProductEntity
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? Brand { get; set; }
        public int? CategoryId { get; set; }
        public string? Description { get; set; }
        public string? MainImageUrl { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        [Timestamp]
        public byte[]? RowVersion { get; set; }

        public CategoryEntity? Category { get; set; }
        public ICollection<ProductImageEntity> Images { get; set; } = new List<ProductImageEntity>();
        public ICollection<ProductSpecificationEntity> Specifications { get; set; } = new List<ProductSpecificationEntity>();
    }
}