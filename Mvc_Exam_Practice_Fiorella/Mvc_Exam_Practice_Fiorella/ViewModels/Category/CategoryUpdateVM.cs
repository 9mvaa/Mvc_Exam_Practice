using System.ComponentModel.DataAnnotations;

namespace Mvc_All.ViewModels.Category
{
    public class CategoryUpdateVM
    {
        [Required]
        [MaxLength(20,ErrorMessage = "Name cannot exceed 20 characters.")]
        public string Name { get; set; }
    }
}
