using E_leaning_Platform.Data;
using E_leaning_Platform.Enums;
using E_leaning_Platform.Interfaces;
using E_leaning_Platform.Models;
using E_leaning_Platform.VeiwModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_leaning_Platform.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IStudentRepository _studentRepository;
        private readonly IInstractorRepository _instractotRepository;
        public AccountController(UserManager<User> userManager, SignInManager<User> signInManager, IStudentRepository studentRepository
            , IInstractorRepository instractotRepository)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _studentRepository = studentRepository;
            _instractotRepository = instractotRepository;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.Role == UserRole.Student)
                {
                    if (string.IsNullOrEmpty(model.College) || string.IsNullOrEmpty(model.University) || model.AcademicYear == null)
                    {
                        ModelState.AddModelError("", "Student data is required");
                        return View(model);
                    }
                }
                if (model.Role == UserRole.Instractor)
                {
                    if (string.IsNullOrEmpty(model.Specialization))
                    {
                        ModelState.AddModelError("", "Instractor data is required");
                        return View(model);
                    }
                }

                    User user = new User()
                {
                    FullName = model.Name,
                    Email = model.Email,
                    UserName = model.Email,
                    Role = model.Role,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    ApprovalStutas = model.Role == UserRole.Student ? ApprovalStutas.Accepted : ApprovalStutas.Bending
                };
                var result = await _userManager.CreateAsync(user , model.Password);
                if (result.Succeeded)
                {
                    if (model.Role == UserRole.Student)
                    {
                        Student student = new Student()
                        {
                            UserId = user.Id,
                            University = model.University,
                            College = model.College,
                            AcademicYear = model.AcademicYear ?? 1
                        };

                        _studentRepository.Add(student);
                        _studentRepository.Save();
                    }
                    if (model.Role == UserRole.Instractor)
                    {
                        if (string.IsNullOrEmpty(model.Specialization))
                        {
                            ModelState.AddModelError("", "Instractor data is required");
                            return View(model);
                        }

                        Instractor instructor = new Instractor()
                        {
                            UserId = user.Id,
                            Specialization = model.Specialization
                        };

                        _instractotRepository.Add(instructor);
                        _instractotRepository.Save();

                        return RedirectToAction("Waiting");
                    }
                    return RedirectToAction("Login");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                    return View(model);
                }
            }
            return View(model);
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                User loginUser = await _userManager.FindByEmailAsync(model.Email);
                if (loginUser != null)
                {
                    if(loginUser.ApprovalStutas == ApprovalStutas.Bending)
                    {
                        ModelState.AddModelError("", "Your account is currently under review by the administration.");
                        return View(model);
                    }
                    if(loginUser.ApprovalStutas == ApprovalStutas.Rejected)
                    {
                        ModelState.AddModelError("", "Your account is Rejected by the administration.");
                        return View(model);
                    }

                    if(!loginUser.IsBanned)
                    {
                        var result = await _signInManager.PasswordSignInAsync(loginUser, model.Password,true,false);
                        if (result.Succeeded)
                        {
                            if (loginUser.Role == UserRole.Admin) return RedirectToAction("Index", "Admin");
                            return RedirectToAction("Index","Home");
                        }
                        ModelState.AddModelError("", "Email or Password is incorrect");
                        return View(model);
                    }
                    ModelState.AddModelError("", "You Are Banned");
                    return View(model);
                }
                ModelState.AddModelError("", "Account not exist may be Email or Password is incorrect");
                return View(model);
            }
            return View(model);
        }
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                User user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null)
                {
                    var result = await _userManager.ChangePasswordAsync(user,model.OldPassword,model.NewPassword);
                    if(result.Succeeded)
                    {
                        return RedirectToAction("Login");
                    }
                    ModelState.AddModelError("", "old Password is incorrect");
                    return View(model);
                }
                ModelState.AddModelError("", "User Not Found");
                return View(model);
            }
            return View(model);
        }
        public async Task<IActionResult>Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Waiting()
        {
            return View();
        }
    }
}