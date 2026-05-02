using E_leaning_Platform.Enums;
using System.ComponentModel.DataAnnotations;

namespace E_leaning_Platform.VeiwModels
{
    public class StudentProfileViewModel
    {
        public UserRole Role { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public string University { get; set; }
        public string College { get; set; }
        [Range(1, 5)]
        public int AcademicYear { get; set; }
        public string? ProfilePicture { get; set; }
    }
}
