namespace UrbanStore.Models
{
    public class ProductSpecification
    {
        public int SpecificationId { get; set; }
        public int ProductId { get; set; }
        public string SpecKey { get; set; } = null!;
        public string SpecValue { get; set; } = null!;
        public int DisplayOrder { get; set; }

        public Product? Product { get; set; }
    }
}
