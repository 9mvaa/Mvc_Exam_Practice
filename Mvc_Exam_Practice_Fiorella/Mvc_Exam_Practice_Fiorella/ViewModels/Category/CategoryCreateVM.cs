using System.ComponentModel.DataAnnotations;

namespace Mvc_All.ViewModels.Category
{
    public class CategoryCreateVM
    {
        [Required]
        [MinLength(4, ErrorMessage = "Name must be at least 4 characters long.")]
        public string Name { get; set; }
    }
}
