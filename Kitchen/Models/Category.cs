using System.ComponentModel.DataAnnotations;

namespace Kitchen.Models
{
    public class Category
    {
        public Category()
        {
            Recipes = new HashSet<Recipe>();
        }

        [Key]
        public int CategoryID { get; set; }

        [Required(ErrorMessage = "Название категории обязательно")]
        [Display(Name = "Название категории")]
        [StringLength(50)]
        public string CategoryName { get; set; } = string.Empty;

        [Display(Name = "Описание")]
        [StringLength(255)]
        public string? Description { get; set; }

        // Навигационное свойство
        public virtual ICollection<Recipe> Recipes { get; set; }
    }
}