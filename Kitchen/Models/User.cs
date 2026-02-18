using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Kitchen.Models
{
    public class User
    {
        public User()
        {
            CreatedRecipes = new HashSet<Recipe>();
            ModifiedRecipes = new HashSet<Recipe>();
            Reviews = new HashSet<Review>();
        }

        [Key]
        public int UserID { get; set; }

        [Required(ErrorMessage = "Имя пользователя обязательно")]
        [Display(Name = "Имя пользователя")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Имя должно быть от 3 до 50 символов")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Неверный формат email")]
        [Display(Name = "Email")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Пароль обязателен")]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        [StringLength(255, MinimumLength = 6, ErrorMessage = "Пароль должен быть минимум 6 символов")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Роль")]
        public string Role { get; set; } = "User";

        [Display(Name = "Дата регистрации")]
        [DataType(DataType.Date)]
        public DateTime RegistrationDate { get; set; }

        [Display(Name = "Последний вход")]
        [DataType(DataType.DateTime)]
        public DateTime? LastLoginDate { get; set; }

        [Display(Name = "Активен")]
        public bool IsActive { get; set; } = true;

        // Навигационные свойства
        public virtual ICollection<Recipe> CreatedRecipes { get; set; }
        public virtual ICollection<Recipe> ModifiedRecipes { get; set; }
        public virtual ICollection<Review> Reviews { get; set; }
    }
}