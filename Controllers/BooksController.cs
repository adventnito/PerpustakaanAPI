using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PerpustakaanAPI.Data;
using PerpustakaanAPI.Models;

namespace PerpustakaanAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BooksController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/books
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var books = await _context.Books
                .Include(b => b.Author)
                .ToListAsync();
            return Ok(new { status = "success", data = books });
        }

        // GET: api/books/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var book = await _context.Books
                .Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
                return NotFound(new { status = "error", message = "Buku tidak ditemukan" });

            return Ok(new { status = "success", data = book });
        }

        // POST: api/books
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Book book)
        {
            var authorExists = await _context.Authors.AnyAsync(a => a.Id == book.AuthorId);
            if (!authorExists)
                return BadRequest(new { status = "error", message = "Author tidak ditemukan" });

            book.CreatedAt = DateTime.UtcNow;
            book.UpdatedAt = DateTime.UtcNow;

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = book.Id },
                new { status = "success", data = book });
        }

        // PUT: api/books/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Book book)
        {
            var existing = await _context.Books.FindAsync(id);
            if (existing == null)
                return NotFound(new { status = "error", message = "Buku tidak ditemukan" });

            var authorExists = await _context.Authors.AnyAsync(a => a.Id == book.AuthorId);
            if (!authorExists)
                return BadRequest(new { status = "error", message = "Author tidak ditemukan" });

            existing.Title = book.Title;
            existing.AuthorId = book.AuthorId;
            existing.Genre = book.Genre;
            existing.Stock = book.Stock;
            existing.PublishedYear = book.PublishedYear;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(new { status = "success", data = existing });
        }

        // DELETE: api/books/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound(new { status = "error", message = "Buku tidak ditemukan" });

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return Ok(new { status = "success", message = "Buku berhasil dihapus" });
        }
    }
}