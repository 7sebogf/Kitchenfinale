using Microsoft.AspNetCore.Mvc;
using Kitchen.Data;
using Microsoft.EntityFrameworkCore;

namespace Kitchen.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var recipes = await _context.Recipes
                .Include(r => r.Category)
                .Where(r => r.IsApproved)
                .OrderByDescending(r => r.CreatedDate)
                .Take(6)
                .ToListAsync();
            return View(recipes);
        }
    }
}