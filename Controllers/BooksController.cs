using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    public class BooksController : Controller
    {
        private readonly LibraryDbContext _context;

        public BooksController(LibraryDbContext context)
        {
            _context = context;
        }

        // READ: Show all books with author and genres
        public async Task<IActionResult> Index()
        {
            var books = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.BookGenres)
                .ThenInclude(bg => bg.Genre)
                .AsNoTracking()
                .ToListAsync();

            return View(books);
        }

        // CREATE GET: Open Add Book page
        public async Task<IActionResult> Create()
        {
            ViewBag.Authors = new SelectList(
                await _context.Authors.ToListAsync(),
                "AuthorID",
                "Name"
            );

            ViewBag.Genres = new MultiSelectList(
                await _context.Genres.ToListAsync(),
                "GenreID",
                "GenreName"
            );

            return View();
        }

        // CREATE POST: Save new book
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book, int[] selectedGenres)
        {
            // Remove validation for navigation properties
            ModelState.Remove("Author");
            ModelState.Remove("BookGenres");

            if (ModelState.IsValid)
            {
                try
                {
                    // Save book first
                    _context.Books.Add(book);
                    await _context.SaveChangesAsync();

                    // Save selected genres in BookGenres table
                    if (selectedGenres != null && selectedGenres.Length > 0)
                    {
                        foreach (var genreId in selectedGenres)
                        {
                            BookGenre bookGenre = new BookGenre
                            {
                                BookID = book.BookID,
                                GenreID = genreId
                            };

                            _context.BookGenres.Add(bookGenre);
                        }

                        await _context.SaveChangesAsync();
                    }

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error while saving book: " + ex.Message);
                }
            }

            // Reload dropdowns if validation fails
            ViewBag.Authors = new SelectList(
                await _context.Authors.ToListAsync(),
                "AuthorID",
                "Name",
                book.AuthorID
            );

            ViewBag.Genres = new MultiSelectList(
                await _context.Genres.ToListAsync(),
                "GenreID",
                "GenreName",
                selectedGenres
            );

            return View(book);
        }

        // EDIT GET: Open Edit Book page
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _context.Books
                .Include(b => b.BookGenres)
                .FirstOrDefaultAsync(b => b.BookID == id);

            if (book == null)
            {
                return NotFound();
            }

            var selectedGenres = book.BookGenres
                .Select(bg => bg.GenreID)
                .ToArray();

            ViewBag.Authors = new SelectList(
                await _context.Authors.ToListAsync(),
                "AuthorID",
                "Name",
                book.AuthorID
            );

            ViewBag.Genres = new MultiSelectList(
                await _context.Genres.ToListAsync(),
                "GenreID",
                "GenreName",
                selectedGenres
            );

            return View(book);
        }

        // EDIT POST: Update book
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Book book, int[] selectedGenres)
        {
            ModelState.Remove("Author");
            ModelState.Remove("BookGenres");

            if (ModelState.IsValid)
            {
                try
                {
                    // Update book details
                    _context.Books.Update(book);

                    // Remove old genre mappings
                    var oldGenres = _context.BookGenres
                        .Where(bg => bg.BookID == book.BookID);

                    _context.BookGenres.RemoveRange(oldGenres);

                    // Add new genre mappings
                    if (selectedGenres != null && selectedGenres.Length > 0)
                    {
                        foreach (var genreId in selectedGenres)
                        {
                            BookGenre bookGenre = new BookGenre
                            {
                                BookID = book.BookID,
                                GenreID = genreId
                            };

                            _context.BookGenres.Add(bookGenre);
                        }
                    }

                    await _context.SaveChangesAsync();

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error while updating book: " + ex.Message);
                }
            }

            ViewBag.Authors = new SelectList(
                await _context.Authors.ToListAsync(),
                "AuthorID",
                "Name",
                book.AuthorID
            );

            ViewBag.Genres = new MultiSelectList(
                await _context.Genres.ToListAsync(),
                "GenreID",
                "GenreName",
                selectedGenres
            );

            return View(book);
        }

        // DELETE GET: Confirm delete page
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.BookGenres)
                .ThenInclude(bg => bg.Genre)
                .FirstOrDefaultAsync(b => b.BookID == id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // DELETE POST: Delete book
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book != null)
            {
                var bookGenres = _context.BookGenres
                    .Where(bg => bg.BookID == id);

                _context.BookGenres.RemoveRange(bookGenres);

                _context.Books.Remove(book);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}