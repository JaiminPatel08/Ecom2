using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UrbanStore.Data.Entities
{
    [Table("WeeklyBestSellers", Schema = "store")]
    public class WeeklyBestSellerEntity
    {
        [Key]
        public int WeeklyBestSellerId { get; set; }

        public int ProductId { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        [ForeignKey("ProductId")]
        public ProductEntity Product { get; set; } = null!;
    }
}
