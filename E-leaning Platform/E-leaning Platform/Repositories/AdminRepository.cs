using E_leaning_Platform.Data;
using E_leaning_Platform.Enums;
using E_leaning_Platform.Interfaces;
using E_leaning_Platform.Models;
using E_leaning_Platform.VeiwModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_leaning_Platform.Repositories
{
    public class AdminRepository: IAdminRepository
    {
        private readonly UserManager<User> _userManager;
        private readonly AppDbContext _context;
        public AdminRepository(UserManager<User> userManager, AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<User?> GetUserByIdAsync(string id)
        {
            return await _userManager.FindByIdAsync(id);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _userManager.Users.Where(u => u.Email == email).FirstOrDefaultAsync();
        }

        public async Task<User?> GetUserByNameAsync(string name)
        {
            return await _userManager.Users.Where(u => u.FullName == name).FirstOrDefaultAsync();
        }

        public List<User> GetAll()
        {
            return _userManager.Users.ToList();
        }

        public bool ChangeRole(string id, string newRole)
        {
            var user = _userManager.FindByIdAsync(id).Result;
            if (user == null) return false;
            if (newRole.ToLower() == "admin") user.Role = UserRole.Admin;
            else if (newRole.ToLower() == "instructor") user.Role = UserRole.Instractor;
            else user.Role = UserRole.Student;
            var result = _userManager.UpdateAsync(user).Result;
            return result.Succeeded;
        }

        public bool CahngeBanStatus(string id , bool banned)
        {
            var user = _userManager.FindByIdAsync(id).Result;
            if (user == null) return false;
            user.IsBanned = banned;
            var result = _userManager.UpdateAsync(user).Result;
            return result.Succeeded;
        }

        public bool Delete(string id)
        {
            var user = _userManager.FindByIdAsync(id).Result;
            if (user == null) return false;
            var result = _userManager.DeleteAsync(user).Result;
            return result.Succeeded;
        }

        public bool AcceptUsers(string id , ApprovalStutas stutas)
        {
            var user = _userManager.FindByIdAsync(id).Result;
            if (user == null) return false;
            user.ApprovalStutas = stutas;
            var result = _userManager.UpdateAsync(user).Result;
            return result.Succeeded;
        }
        public void UpdateUser(User user, AdminProfileViewModel admin)
        {
            user.Email = admin.Email;
            user.FullName = admin.Name;
            user.ProfilePicture = admin.ProfilePicture;
        }
        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
