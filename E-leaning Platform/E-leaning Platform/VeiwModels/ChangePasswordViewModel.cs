using System.ComponentModel.DataAnnotations;

namespace E_leaning_Platform.VeiwModels
{
    public class ChangePasswordViewModel
    {
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string OldPassword { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Password Doesn't Match")]
        public string ConfirmNewPassword { get; set; }
    }
}
