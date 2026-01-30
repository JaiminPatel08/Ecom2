using System;
using System.ComponentModel.DataAnnotations;

namespace UrbanStore.Data.Entities
{
    public class CategoryEntity
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        [Timestamp]
        public byte[]? RowVersion { get; set; }
    }
}
