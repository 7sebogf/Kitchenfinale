using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kitchen.Models
{
    public class Recipe
    {
        public Recipe()
        {
            Reviews = new HashSet<Review>();
        }

        [Key]
        public int RecipeID { get; set; }

        [Required(ErrorMessage = "Название рецепта обязательно")]
        [Display(Name = "Название рецепта")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Название должно быть от 3 до 100 символов")]
        public string RecipeName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Описание обязательно")]
        [Display(Name = "Описание")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Описание должно быть от 10 до 500 символов")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Категория обязательна")]
        [Display(Name = "Категория")]
        public int CategoryID { get; set; }

        [Required(ErrorMessage = "Имя автора обязательно")]
        [Display(Name = "Автор")]
        [StringLength(100)]
        public string AuthorName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Время приготовления обязательно")]
        [Display(Name = "Время приготовления (мин)")]
        [Range(1, 1440, ErrorMessage = "Время должно быть от 1 до 1440 минут")]
        public int CookingTime { get; set; }

        [Required(ErrorMessage = "Сложность обязательна")]
        [Display(Name = "Сложность")]
        public string Difficulty { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ингредиенты обязательны")]
        [Display(Name = "Ингредиенты")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Ингредиенты должны быть от 10 до 1000 символов")]
        public string Ingredients { get; set; } = string.Empty;

        [Required(ErrorMessage = "Инструкция обязательна")]
        [Display(Name = "Инструкция приготовления")]
        [StringLength(2000, MinimumLength = 20, ErrorMessage = "Инструкция должна быть от 20 до 2000 символов")]
        public string Instructions { get; set; } = string.Empty;

        [Display(Name = "URL изображения (можно оставить пустым)")]
        [StringLength(255)]
        public string? ImageURL { get; set; }

        [Display(Name = "Дата создания")]
        [DataType(DataType.DateTime)]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "Создал")]
        public int CreatedBy { get; set; }

        [Display(Name = "Дата изменения")]
        [DataType(DataType.DateTime)]
        public DateTime? LastModifiedDate { get; set; }

        [Display(Name = "Изменил")]
        public int? LastModifiedBy { get; set; }

        [Display(Name = "Просмотры")]
        public int ViewsCount { get; set; } = 0;

        [Display(Name = "Одобрен")]
        public bool IsApproved { get; set; } = true;

        // Навигационные свойства
        [ForeignKey("CategoryID")]
        public virtual Category? Category { get; set; }

        [ForeignKey("CreatedBy")]
        public virtual User? Creator { get; set; }

        [ForeignKey("LastModifiedBy")]
        public virtual User? Modifier { get; set; }

        public virtual ICollection<Review> Reviews { get; set; }
    }

    // Вспомогательный класс для списка сложности
    public static class DifficultyLevels
    {
        public static readonly List<string> Levels = new List<string>
        {
            "Легкий",
            "Средний",
            "Сложный"
        };
    }
}