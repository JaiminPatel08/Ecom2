using System.ComponentModel.DataAnnotations;

namespace UrbanStore.Models
{
    public class CategoryCreateViewModel
    {
        [Required(ErrorMessage = "Category Name is required")]
        [Display(Name = "Category Name")]
        public string CategoryName { get; set; } = null!;
    }
}
