using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kitchen.Models
{
    public class Review
    {
        [Key]
        public int ReviewID { get; set; }

        [Required]
        public int RecipeID { get; set; }

        [Required]
        public int UserID { get; set; }

        [Required(ErrorMessage = "Оценка обязательна")]
        [Display(Name = "Оценка")]
        [Range(1, 5, ErrorMessage = "Оценка должна быть от 1 до 5")]
        public int Rating { get; set; }

        [Display(Name = "Комментарий")]
        [StringLength(500)]
        public string? Comment { get; set; }

        [Display(Name = "Дата отзыва")]
        [DataType(DataType.DateTime)]
        public DateTime ReviewDate { get; set; } = DateTime.Now;

        // Навигационные свойства
        [ForeignKey("RecipeID")]
        public virtual Recipe? Recipe { get; set; }

        [ForeignKey("UserID")]
        public virtual User? User { get; set; }
    }
}