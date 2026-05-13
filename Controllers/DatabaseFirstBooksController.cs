using LibraryManagementSystem.DatabaseFirstModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    public class DatabaseFirstBooksController : Controller
    {
        private readonly ExistingLibraryDbContext _context;

        public DatabaseFirstBooksController(ExistingLibraryDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var books = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genres)
                .AsNoTracking()
                .ToListAsync();

            return View(books);
        }
    }
}