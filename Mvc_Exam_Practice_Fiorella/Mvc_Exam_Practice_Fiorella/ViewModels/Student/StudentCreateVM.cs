using System.ComponentModel.DataAnnotations;

namespace Mvc_All.ViewModels.Student
{
    public class StudentCreateVM
    {
        [Required(ErrorMessage = "Name is required")]
        [MinLength(2, ErrorMessage = "Ad 2 herfden ibaret ola bilmez")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Surname is required")]
        public string Surname { get; set; }
        [Required(ErrorMessage = "Age is required")]
        public int Age { get; set; }
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }
        
        [Required(ErrorMessage = "Address is required")]
        public string Adress { get; set; }
        [Required(ErrorMessage = "Grade is required")]
        public decimal Grade { get; set; }
        [Required(ErrorMessage = "Group is required")]
        public string Group { get; set; }
        [Required(ErrorMessage = "Phone number is required")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "Faculty is required")]
        public string Faculty { get; set; }
    }
}
