using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace macroAPI.Models
{
    public class Entry
    {
        [Key]
        public long IdEntry { get; set; }

        [ForeignKey("IdFood")]
        public Food Food { get; set; }
        public long IdFood { get; set; }

        [ForeignKey("IdUser")]
        public User User { get; set; }
        public long IdUser { get; set; }

        public float ServingSize { get; set; }
        public DateTime Date { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}