using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UrbanStore.Data.Entities
{
    [Table("UserAddresses", Schema = "store")]
    public class UserAddressEntity
    {
        [Key]
        public int AddressId { get; set; }

        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty; // Added

        [Required]
        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty; // Added

        [Required]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty; // Added

        [Required]
        [MaxLength(255)]
        public string AddressLine { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Pincode { get; set; } = string.Empty;

        public bool IsDefault { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // Added

        // Navigation
        [ForeignKey("UserId")]
        public UserEntity User { get; set; } = null!;
    }
}
