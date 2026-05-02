using E_leaning_Platform.Enums;
using E_leaning_Platform.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_leaning_Platform.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly IAdminRepository _adminRepository;

        public AdminController(IAdminRepository adminRepository)
        {
            _adminRepository = adminRepository;
        }

        public IActionResult Index()
        {
            return View();
        }

        public bool IsAdminAsync()
        {
            var user = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(user == null) return false;
            var role = _adminRepository.GetUserByIdAsync(user).Result;
            return role != null && role.Role == UserRole.Admin;
        }

        public IActionResult GetAll()
        {
            if (!IsAdminAsync()) return Forbid();
            var users = _adminRepository.GetAll();
            if (users == null || users.Count == 0) return NotFound();
            return View(users);
        }

        public async Task<IActionResult> GetByIdAsync(string id)
        {
            if (!IsAdminAsync()) return Forbid();
            var user = await _adminRepository.GetUserByIdAsync(id);
            if (user == null) return NotFound();
            return View(user);
        }
        public async Task<IActionResult> GetByNameAsync(string name)
        {
            if (!IsAdminAsync()) return Forbid();
            var user = await _adminRepository.GetUserByNameAsync(name);
            if (user == null) return NotFound();
            return View(user);
        }
        public async Task<IActionResult> GetByEmailAsync(string email)
        {
            if (!IsAdminAsync()) return Forbid();
            var user = await _adminRepository.GetUserByEmailAsync(email);
            if (user == null) return NotFound();
            return View(user);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangeRole(string id, string newRole)
        {
            if (!IsAdminAsync()) return Forbid();
            var user = _adminRepository.ChangeRole(id, newRole);
            return user ? RedirectToAction("GetAll"):NotFound();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangeBanStatus(string id, bool isBanned)
        {
            if (!IsAdminAsync()) return Forbid();
            var user = _adminRepository.CahngeBanStatus(id, isBanned);
            return user ? RedirectToAction("GetAll"):NotFound();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(string id)
        {
            if (!IsAdminAsync()) return Forbid();
            var user = _adminRepository.Delete(id);
            return user ? RedirectToAction("GetAll"):NotFound();
        }
        [HttpGet]
        public IActionResult AcceptUsers()
        {
            if (!IsAdminAsync()) return Forbid();
            var pendingUsers = _adminRepository.GetAll().Where(u => u.ApprovalStutas == ApprovalStutas.Bending).ToList();
            return View(pendingUsers);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AcceptUsers(string id , ApprovalStutas stutas)
        {
            if (!IsAdminAsync()) return Forbid();
            var user = _adminRepository.AcceptUsers(id,stutas);
            return user ? RedirectToAction("AcceptUsers"):NotFound();
        }
    }
}
