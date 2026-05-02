using E_leaning_Platform.Enums;
using Microsoft.AspNetCore.Identity;

namespace E_leaning_Platform.Models
{
    public class User:IdentityUser
    {
        public string FullName { get; set; }
        public string? ProfilePicture { get; set; }
        public UserRole Role { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsBanned { get; set; } = false;
        public ApprovalStutas ApprovalStutas { get; set; }
        public virtual Student? Student { get; set; }
        public virtual Instractor? Instractor { get; set; }
    }
}