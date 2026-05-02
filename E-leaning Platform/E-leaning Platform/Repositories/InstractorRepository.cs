using E_leaning_Platform.Data;
using E_leaning_Platform.Interfaces;
using E_leaning_Platform.Models;
using E_leaning_Platform.VeiwModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_leaning_Platform.Repositories
{
    public class InstractorRepository: IInstractorRepository
    {
        private readonly AppDbContext _context;
        public InstractorRepository(UserManager<User> userManager, AppDbContext context)
        {
            _context = context;
        }
        public void Add(Instractor instractor)
        {
            _context.instractors.Add(instractor);
        }
        public Instractor GetAllData(User user)
        {
            var instructor = _context.instractors.Include(u => u.User).FirstOrDefault(i => i.UserId == user.Id);
            return instructor;
        }
        public void UpdateAllData(User user , InstructorProfileViewModel instructor)
        {
            var instructorData = _context.instractors.Include(u => u.User).FirstOrDefault(i => i.UserId == user.Id);
            instructorData.User.FullName = instructor.Name;
            instructorData.User.Email = instructor.Email;
            instructorData.User.ProfilePicture = instructor.ProfilePicture;
            instructorData.Specialization = instructor.Specialization;
            instructorData.User.UpdatedAt = DateTime.UtcNow;
        }
        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
