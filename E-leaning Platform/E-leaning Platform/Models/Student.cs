namespace E_leaning_Platform.Models
{
    public class Student
    {
        public int Id { get; set; }

        public string UserId { get; set; }
        public User User { get; set; }
        public string University { get; set; }
        public string College { get; set; }
        public int AcademicYear { get; set; }
    }
}
