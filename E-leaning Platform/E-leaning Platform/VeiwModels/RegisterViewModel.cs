using E_leaning_Platform.Enums;
using System.ComponentModel.DataAnnotations;

namespace E_leaning_Platform.VeiwModels
{
    public class RegisterViewModel
    {
        [Required]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Compare("Password",ErrorMessage = "Password Doesn't Match")]
        public string ConfirmPassword { get; set; }
        public UserRole Role { get; set; }
        public string? University { get; set; }
        public string? College { get; set; }
        [Range(1,5)]
        public int? AcademicYear { get; set; }
        public string? Specialization { get; set; }
    }
}
