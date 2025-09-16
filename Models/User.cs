using System.ComponentModel.DataAnnotations;

namespace macroAPI.Models
{
    public class User
    {
        [Key]
        public long IdUser { get; set; }

        public required string UserName { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public required UserProfile UserProfile { get; set; }
        public required ICollection<Food> Food { get; set; }
        public required ICollection<Entry> Entry { get; set; }
    }
}