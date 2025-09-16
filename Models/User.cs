using System.ComponentModel.DataAnnotations;

namespace macroAPI.Models
{
    public class User
    {
        [Key]
        public long IdUser { get; set; }

        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public UserProfile UserProfile { get; set; }
        public ICollection<Food> Food { get; set; }
        public ICollection<Entry> Entry { get; set; }
    }
}