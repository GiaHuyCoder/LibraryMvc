using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LibraryMvc.Data;
using LibraryMvc.Models;

namespace LibraryMvc.Controllers
{
    public class BorrowsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BorrowsController(ApplicationDbContext context)
        {
            _context = context;
        }

       
        public async Task<IActionResult> Index()
        {
            var borrows = _context.Borrows.Include(b => b.Book);
            return View(await borrows.ToListAsync());
        }

       
        public IActionResult Create()
        {
            ViewData["BookId"] = new SelectList(_context.Books.Where(b => b.Quantity > 0), "Id", "Title");
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BorrowerName,BorrowDate,BookId")] Borrow borrow)
        {
            var book = await _context.Books.FindAsync(borrow.BookId);

            if (book == null)
            {
                return NotFound();
            }

            if (book.Quantity <= 0)
            {
                ModelState.AddModelError("", "Sách này đã hết, không thể mượn.");
                ViewData["BookId"] = new SelectList(_context.Books.Where(b => b.Quantity > 0), "Id", "Title", borrow.BookId);
                return View(borrow);
            }

            book.Quantity--;
            _context.Update(book);

            _context.Borrows.Add(borrow);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
