using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PerpustakaanAPI.Data;
using PerpustakaanAPI.Models;

namespace PerpustakaanAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthorsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/authors
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var authors = await _context.Authors.ToListAsync();
            return Ok(new { status = "success", data = authors });
        }

        // GET: api/authors/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null)
                return NotFound(new { status = "error", message = "Author tidak ditemukan" });

            return Ok(new { status = "success", data = author });
        }

        // POST: api/authors
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Author author)
        {
            author.CreatedAt = DateTime.UtcNow;
            author.UpdatedAt = DateTime.UtcNow;

            _context.Authors.Add(author);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = author.Id },
                new { status = "success", data = author });
        }

        // PUT: api/authors/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Author author)
        {
            var existing = await _context.Authors.FindAsync(id);
            if (existing == null)
                return NotFound(new { status = "error", message = "Author tidak ditemukan" });

            existing.Name = author.Name;
            existing.Nationality = author.Nationality;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(new { status = "success", data = existing });
        }

        // DELETE: api/authors/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null)
                return NotFound(new { status = "error", message = "Author tidak ditemukan" });

            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
            return Ok(new { status = "success", message = "Author berhasil dihapus" });
        }
    }
}