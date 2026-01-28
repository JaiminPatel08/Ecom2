using System.ComponentModel.DataAnnotations;

namespace UrbanStore.Models
{
    public class CategoryEditViewModel
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Category Name is required")]
        [Display(Name = "Category Name")]
        public string CategoryName { get; set; } = null!;

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }
    }
}
