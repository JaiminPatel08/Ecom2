using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UrbanStore.Data.Entities
{
    [Table("OrderItems", Schema = "store")]
    public class OrderItemEntity
    {
        [Key]
        public int OrderItemId { get; set; }

        public int OrderId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; } // Snapshot price at time of order

        // Navigation properties
        [ForeignKey("OrderId")]
        public OrderEntity Order { get; set; } = null!;

        [ForeignKey("ProductId")]
        public ProductEntity Product { get; set; } = null!;
    }
}
