using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using UrbanStore.Data.Entities;

namespace UrbanStore.Models
{
    public class CheckoutViewModel
    {
        // 1. Saved Addresses
        public List<UserAddressEntity> SavedAddresses { get; set; } = new List<UserAddressEntity>();

        // 2. New Address Form (Used if adding new)
        public AddressFormModel NewAddress { get; set; } = new AddressFormModel();

        // 3. Cart Summary (Read-Only)
        public List<CartItem> CartItems { get; set; } = new List<CartItem>();
        public decimal GrandTotal => CartItems?.Sum(x => x.Total) ?? 0;
    }

    public class AddressFormModel
    {
        [Required(ErrorMessage = "Full Name is required")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address Line is required")]
        [MaxLength(255)]
        public string AddressLine { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required")]
        [MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pincode is required")]
        [RegularExpression(@"^\d{5,6}$", ErrorMessage = "Pincode must be 5-6 digits")]
        [MaxLength(10)]
        public string Pincode { get; set; } = string.Empty;
    }
}
