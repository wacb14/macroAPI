using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace macroAPI.Models
{
    public class UserProfile
    {
        [Key]
        public long IdUserProfile { get; set; }

        [ForeignKey("UserId")]
        public required User User { get; set; }
        public long UserId { get; set; }

        public bool Gender { get; set; }
        public float Weight { get; set; }
        public float Height { get; set; }
        public DateTime BirthDate { get; set; }
        public float ActivityLevel { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}