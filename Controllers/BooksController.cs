using LibraryManagementSystem_Bincom_Test_Intermediate.Data;
using LibraryManagementSystem_Bincom_Test_Intermediate.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem_Bincom_Test_Intermediate.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/books")]
    public class BooksController : Controller
    {
        private readonly LibraryContext _context;

        public BooksController(LibraryContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetBooks()
        {
            return Ok(await _context.Books.ToListAsync());
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddBook(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return Ok(book);
        }

        // LINQ
        [HttpGet("by-author")]
        public IActionResult GroupByAuthor()
        {
            var result = _context.Books
            .GroupBy(b => b.Author)
            .Select(g => new { Author = g.Key, Books = g.ToList() });


            return Ok(result);
        }

        [HttpGet("top-borrowed")]
        public IActionResult TopBorrowed()
        {
            return Ok(_context.Books
            .OrderByDescending(b => b.TimesBorrowed)
            .Take(3)
            .ToList());
        }

        // External API
        [HttpGet("external/{id}")]
        public async Task<IActionResult> ExternalBook(int id)
        {
            await Task.Delay(2000); // simulate slow API
            return Ok(await _context.Books.FindAsync(id));
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
