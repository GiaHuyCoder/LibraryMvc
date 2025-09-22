using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryMvc.Data;
using LibraryMvc.Models;

namespace LibraryMvc.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BooksController(ApplicationDbContext context)
        {
            _context = context;
        }

      
        public async Task<IActionResult> Index(string searchString, int page = 1)
        {
            int pageSize = 5;

            
            var booksQuery = _context.Books
                .Include(b => b.Category)
                .AsQueryable();

            
            if (!string.IsNullOrEmpty(searchString))
            {
                booksQuery = booksQuery.Where(b =>
                    b.Title.Contains(searchString) ||
                    b.Author.Contains(searchString));
            }

            
            int totalBooks = await booksQuery.CountAsync();

           
            var books = await booksQuery
                .OrderBy(b => b.Title)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalBooks / pageSize);
            ViewBag.SearchString = searchString;

            return View(books);
        }

       
    }
}
