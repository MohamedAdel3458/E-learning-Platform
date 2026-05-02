using E_leaning_Platform.Enums;
using System.ComponentModel.DataAnnotations;

namespace E_leaning_Platform.VeiwModels
{
    public class InstructorProfileViewModel
    {
        public UserRole Role { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public string Specialization { get; set; }
        public string? ProfilePicture { get; set; }
    }
}
