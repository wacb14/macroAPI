using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace macroAPI.Models
{
    public class Food
    {
        [Key]
        public long IdFood { get; set; }

        [ForeignKey("IdUser")]
        public User User { get; set; }
        public long IdUser { get; set; }

        public string FoodName { get; set; }
        public float ServingSize { get; set; }
        public float Proteins { get; set; }
        public float Carbs { get; set; }
        public float Fats { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public ICollection<Entry> Entry { get; set; }
    }
}