using E_leaning_Platform.Enums;
using E_leaning_Platform.Interfaces;
using E_leaning_Platform.Models;
using E_leaning_Platform.Repositories;
using E_leaning_Platform.VeiwModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_leaning_Platform.Controllers
{
    public class ProfileController : Controller
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IAdminRepository _adminRepository;
        private readonly IInstractorRepository _InstractorRepository;

        public ProfileController(UserManager<User> userManager,IStudentRepository studentRepository, IAdminRepository adminRepository, IInstractorRepository instractorRepository)
        {
            _studentRepository = studentRepository;
            _adminRepository = adminRepository;
            _InstractorRepository = instractorRepository;
        }

        public IActionResult GetProfile()
        {
            var user = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (user == null) return NotFound();
            var userRole = _adminRepository.GetUserByIdAsync(user).Result;
            if (userRole == null) return NotFound();
            if (userRole.Role == UserRole.Student)
            {
                var student = _studentRepository.GetAllData(userRole);
                return View("StudentProfile",new StudentProfileViewModel
                {
                    Name = student.User.FullName,
                    ProfilePicture = student.User.ProfilePicture,
                    Email = student.User.Email,
                    Role = userRole.Role,
                    University = student.University,
                    College = student.College,
                    AcademicYear = student.AcademicYear,
                });
            }
            if (userRole.Role == UserRole.Instractor)
            {
                var instrucor = _InstractorRepository.GetAllData(userRole);
                return View("InstructorProfile",new InstructorProfileViewModel
                {
                    Name = instrucor.User.FullName,
                    ProfilePicture = instrucor.User.ProfilePicture,
                    Email = instrucor.User.Email,
                    Role = userRole.Role,
                    Specialization = instrucor.Specialization,
                });
            }
            return View("AdminProfile",new AdminProfileViewModel
            {
                Name = userRole.FullName,
                ProfilePicture = userRole.ProfilePicture,
                Email = userRole.Email,
                Role = userRole.Role,
            });
        }
        [HttpPost]
        public IActionResult UpdateStudentProfile(StudentProfileViewModel student)
        {
            var user = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (user == null) return NotFound();
            var userRole = _adminRepository.GetUserByIdAsync(user).Result;
            if (userRole == null) return NotFound();
            if(userRole.Role == UserRole.Student)
            {
                _studentRepository.UpdateAllData(userRole, student);
                _studentRepository.Save();
                return RedirectToAction("GetProfile");
            }
            return Unauthorized();
        }
        [HttpPost]
        public IActionResult UpdateInstructorProfile(InstructorProfileViewModel instructor)
        {
            var user = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (user == null) return NotFound();
            var userRole = _adminRepository.GetUserByIdAsync(user).Result;
            if (userRole == null) return NotFound();
            if (userRole.Role == UserRole.Instractor)
            {
                _InstractorRepository.UpdateAllData(userRole, instructor);
                _InstractorRepository.Save();
                return RedirectToAction("GetProfile");
            }
            return Unauthorized();
        }
        [HttpPost]
        public IActionResult UpdateAdminProfile(AdminProfileViewModel admin)
        {
            var user = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (user == null) return NotFound();
            var userRole = _adminRepository.GetUserByIdAsync(user).Result;
            if (userRole == null) return NotFound();
            if (userRole.Role == UserRole.Admin)
            {
                _adminRepository.UpdateUser(userRole, admin);
                _adminRepository.Save();
                return RedirectToAction("GetProfile");
            }
            return Unauthorized();
        }
        [HttpPost]
        public IActionResult Delete()
        {
            var user = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (user == null) return NotFound();
            var userRole = _adminRepository.GetUserByIdAsync(user).Result;
            if (userRole == null) return NotFound();
            _adminRepository.Delete(userRole.Id);
            return RedirectToAction("Login","Account");
        }
    }
}