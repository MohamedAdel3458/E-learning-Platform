using E_leaning_Platform.Models;
using E_leaning_Platform.VeiwModels;

namespace E_leaning_Platform.Interfaces
{
    public interface IInstractorRepository
    {
        void Add(Instractor instractor);
        Instractor GetAllData(User user);
        void UpdateAllData(User user, InstructorProfileViewModel instructor);
        void Save();
    }
}
