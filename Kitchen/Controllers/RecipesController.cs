using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Kitchen.Data;
using Kitchen.Models;

namespace Kitchen.Controllers
{
    public class RecipesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RecipesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Recipes - ОБЩАЯ ТАБЛИЦА с фильтрацией, сортировкой и поиском
        public async Task<IActionResult> Index(string searchTerm, int? categoryId,
                                                string? difficulty, int? maxTime,
                                                string? sortBy, string? sortOrder)
        {
            // Базовый запрос
            var query = _context.Recipes
                .Include(r => r.Category)
                .Include(r => r.Reviews)
                .Where(r => r.IsApproved)
                .AsQueryable();

            // ПОИСК
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(r => r.RecipeName.Contains(searchTerm) ||
                                        r.Description.Contains(searchTerm) ||
                                        r.Ingredients.Contains(searchTerm));
            }

            // ФИЛЬТРАЦИЯ
            if (categoryId.HasValue)
            {
                query = query.Where(r => r.CategoryID == categoryId);
            }

            if (!string.IsNullOrEmpty(difficulty))
            {
                query = query.Where(r => r.Difficulty == difficulty);
            }

            if (maxTime.HasValue)
            {
                query = query.Where(r => r.CookingTime <= maxTime);
            }

            // СОРТИРОВКА
            sortBy = sortBy ?? "RecipeName";
            sortOrder = sortOrder ?? "ASC";

            switch (sortBy)
            {
                case "CookingTime":
                    query = sortOrder == "ASC" ?
                        query.OrderBy(r => r.CookingTime) :
                        query.OrderByDescending(r => r.CookingTime);
                    break;
                case "ViewsCount":
                    query = sortOrder == "ASC" ?
                        query.OrderBy(r => r.ViewsCount) :
                        query.OrderByDescending(r => r.ViewsCount);
                    break;
                default: // RecipeName
                    query = sortOrder == "ASC" ?
                        query.OrderBy(r => r.RecipeName) :
                        query.OrderByDescending(r => r.RecipeName);
                    break;
            }

            var recipes = await query.ToListAsync();

            // Подготовка данных для фильтров
            var viewModel = new RecipeSearchViewModel
            {
                SearchTerm = searchTerm,
                CategoryID = categoryId,
                Difficulty = difficulty,
                MaxCookingTime = maxTime,
                SortBy = sortBy,
                SortOrder = sortOrder,
                Recipes = recipes,
                CategoryList = new SelectList(await _context.Categories.ToListAsync(), "CategoryID", "CategoryName"),
                DifficultyList = new SelectList(DifficultyLevels.Levels)
            };

            return View(viewModel);
        }

        // GET: Recipes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipe = await _context.Recipes
                .Include(r => r.Category)
                .Include(r => r.Creator)
                .Include(r => r.Reviews)
                    .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(m => m.RecipeID == id);

            if (recipe == null)
            {
                return NotFound();
            }

            // Увеличиваем счетчик просмотров
            recipe.ViewsCount++;
            await _context.SaveChangesAsync();

            return View(recipe);
        }

        // GET: Recipes/Create (ТОЛЬКО ДЛЯ АДМИНА)
        public async Task<IActionResult> Create()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                TempData["ErrorMessage"] = "У вас нет прав для добавления рецептов";
                return RedirectToAction("Index");
            }

            ViewBag.CategoryID = new SelectList(await _context.Categories.ToListAsync(), "CategoryID", "CategoryName");
            ViewBag.DifficultyList = new SelectList(DifficultyLevels.Levels);

            return View();
        }

        // POST: Recipes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Recipe recipe)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            var userId = HttpContext.Session.GetString("UserID");

            if (userRole != "Admin" || string.IsNullOrEmpty(userId))
            {
                TempData["ErrorMessage"] = "У вас нет прав для добавления рецептов";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                recipe.CreatedBy = int.Parse(userId);
                recipe.CreatedDate = DateTime.Now;
                recipe.IsApproved = true;

                _context.Add(recipe);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Рецепт успешно добавлен!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CategoryID = new SelectList(await _context.Categories.ToListAsync(), "CategoryID", "CategoryName", recipe.CategoryID);
            ViewBag.DifficultyList = new SelectList(DifficultyLevels.Levels, recipe.Difficulty);

            return View(recipe);
        }

        // GET: Recipes/Edit/5 (ТОЛЬКО ДЛЯ АДМИНА)
        public async Task<IActionResult> Edit(int? id)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                TempData["ErrorMessage"] = "У вас нет прав для редактирования рецептов";
                return RedirectToAction("Index");
            }

            if (id == null)
            {
                return NotFound();
            }

            var recipe = await _context.Recipes.FindAsync(id);
            if (recipe == null)
            {
                return NotFound();
            }

            ViewBag.CategoryID = new SelectList(await _context.Categories.ToListAsync(), "CategoryID", "CategoryName", recipe.CategoryID);
            ViewBag.DifficultyList = new SelectList(DifficultyLevels.Levels, recipe.Difficulty);

            return View(recipe);
        }

        // POST: Recipes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Recipe recipe)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            var userId = HttpContext.Session.GetString("UserID");

            if (userRole != "Admin" || string.IsNullOrEmpty(userId))
            {
                TempData["ErrorMessage"] = "У вас нет прав для редактирования рецептов";
                return RedirectToAction("Index");
            }

            if (id != recipe.RecipeID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    recipe.LastModifiedBy = int.Parse(userId);
                    recipe.LastModifiedDate = DateTime.Now;

                    _context.Update(recipe);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Рецепт успешно обновлен!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RecipeExists(recipe.RecipeID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CategoryID = new SelectList(await _context.Categories.ToListAsync(), "CategoryID", "CategoryName", recipe.CategoryID);
            ViewBag.DifficultyList = new SelectList(DifficultyLevels.Levels, recipe.Difficulty);

            return View(recipe);
        }

        // GET: Recipes/Delete/5 (ТОЛЬКО ДЛЯ АДМИНА)
        public async Task<IActionResult> Delete(int? id)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                TempData["ErrorMessage"] = "У вас нет прав для удаления рецептов";
                return RedirectToAction("Index");
            }

            if (id == null)
            {
                return NotFound();
            }

            var recipe = await _context.Recipes
                .Include(r => r.Category)
                .FirstOrDefaultAsync(m => m.RecipeID == id);

            if (recipe == null)
            {
                return NotFound();
            }

            return View(recipe);
        }

        // POST: Recipes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                TempData["ErrorMessage"] = "У вас нет прав для удаления рецептов";
                return RedirectToAction("Index");
            }

            var recipe = await _context.Recipes.FindAsync(id);
            if (recipe != null)
            {
                _context.Recipes.Remove(recipe);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Рецепт успешно удален!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool RecipeExists(int id)
        {
            return _context.Recipes.Any(e => e.RecipeID == id);
        }
    }
}