using System.ComponentModel.DataAnnotations;

namespace Mvc_All.ViewModels.Student
{
    public class StudentUpdateVM
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Surname { get; set; }
        [Required]
        public int Age { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Adress { get; set; }
        [Required]
        public decimal Grade { get; set; }
        [Required]
        public string Group { get; set; }
        [Required]
        public string Phone { get; set; }
        [Required]
        public string Faculty { get; set; }
    }
}
