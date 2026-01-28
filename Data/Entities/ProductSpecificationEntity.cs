using System;

namespace UrbanStore.Data.Entities
{
    public class ProductSpecificationEntity
    {
        public int SpecificationId { get; set; }
        public int ProductId { get; set; }
        public string SpecKey { get; set; } = null!;
        public string SpecValue { get; set; } = null!;
        public int DisplayOrder { get; set; }

        public ProductEntity? Product { get; set; }
    }
}
