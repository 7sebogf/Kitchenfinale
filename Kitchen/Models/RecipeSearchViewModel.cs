using Microsoft.AspNetCore.Mvc.Rendering;

namespace Kitchen.Models
{
    public class RecipeSearchViewModel
    {
        public string? SearchTerm { get; set; }
        public int? CategoryID { get; set; }
        public string? Difficulty { get; set; }
        public int? MaxCookingTime { get; set; }
        public string? SortBy { get; set; } = "RecipeName";
        public string? SortOrder { get; set; } = "ASC";

        public List<Recipe>? Recipes { get; set; }
        public SelectList? CategoryList { get; set; }
        public SelectList? DifficultyList { get; set; }
        public SelectList? SortByList { get; set; }

        public RecipeSearchViewModel()
        {
            SortByList = new SelectList(new[]
            {
                new { Value = "RecipeName", Text = "Названию" },
                new { Value = "CookingTime", Text = "Времени приготовления" },
                new { Value = "Rating", Text = "Рейтингу" },
                new { Value = "ViewsCount", Text = "Просмотрам" }
            }, "Value", "Text");
        }
    }
}