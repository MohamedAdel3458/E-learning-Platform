using E_leaning_Platform.Enums;
using E_leaning_Platform.Models;
using E_leaning_Platform.VeiwModels;

namespace E_leaning_Platform.Interfaces
{
    public interface IAdminRepository
    {
        Task<User?> GetUserByIdAsync(string id);
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByNameAsync(string name);
        List<User> GetAll();
        bool ChangeRole(string id, string newRole);
        bool CahngeBanStatus(string id, bool banned);
        bool Delete(string id);
        bool AcceptUsers(string id, ApprovalStutas stutas);
        void UpdateUser(User user,AdminProfileViewModel admin);
        void Save();
    }
}
