namespace E_leaning_Platform.Models
{
    public class Instractor
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public User User { get; set; }
        public string Specialization { get; set; }
    }
}
