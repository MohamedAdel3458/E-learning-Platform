using E_leaning_Platform.Models;
using E_leaning_Platform.VeiwModels;

namespace E_leaning_Platform.Interfaces
{
    public interface IStudentRepository
    {
        void Add(Student student);
        Student GetAllData(User user);
        void UpdateAllData(User user, StudentProfileViewModel student);
        void Save();
    }
}
