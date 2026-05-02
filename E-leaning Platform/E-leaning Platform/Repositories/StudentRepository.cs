using E_leaning_Platform.Data;
using E_leaning_Platform.Interfaces;
using E_leaning_Platform.Models;
using E_leaning_Platform.VeiwModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_leaning_Platform.Repositories
{
    public class StudentRepository: IStudentRepository
    {
        private readonly AppDbContext _context;
        public StudentRepository(UserManager<User> userManager, AppDbContext context)
        {
            _context = context;
        }
        public void Add(Student student)
        {
            _context.Students.Add(student);
        }
        public Student GetAllData(User user)
        {
            var student = _context.Students.Include(u => u.User).FirstOrDefault(s => s.UserId == user.Id);
            return student;
        }

        public void UpdateAllData(User user,StudentProfileViewModel student)
        {
            var studentdata = _context.Students.Include(u => u.User).FirstOrDefault(s => s.UserId == user.Id);
            studentdata.User.FullName = student.Name;
            studentdata.User.Email = student.Email;
            studentdata.College = student.College;
            studentdata.University = student.University;
            studentdata.AcademicYear = student.AcademicYear;
            studentdata.User.ProfilePicture = student.ProfilePicture;
            studentdata.User.UpdatedAt = DateTime.UtcNow;
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
