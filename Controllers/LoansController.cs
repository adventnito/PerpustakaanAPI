using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PerpustakaanAPI.Data;
using PerpustakaanAPI.Models;

namespace PerpustakaanAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoansController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LoansController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/loans
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var loans = await _context.Loans
                .Include(l => l.Book)
                .ToListAsync();
            return Ok(new { status = "success", data = loans });
        }

        // GET: api/loans/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var loan = await _context.Loans
                .Include(l => l.Book)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (loan == null)
                return NotFound(new { status = "error", message = "Data peminjaman tidak ditemukan" });

            return Ok(new { status = "success", data = loan });
        }

        // POST: api/loans
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Loan loan)
        {
            var book = await _context.Books.FindAsync(loan.BookId);
            if (book == null)
                return NotFound(new { status = "error", message = "Buku tidak ditemukan" });

            if (book.Stock <= 0)
                return BadRequest(new { status = "error", message = "Stok buku habis" });

            book.Stock -= 1;
            loan.Status = "borrowed";
            loan.CreatedAt = DateTime.UtcNow;
            loan.UpdatedAt = DateTime.UtcNow;

            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = loan.Id },
                new { status = "success", data = loan });
        }

        // PUT: api/loans/1 (kembalikan buku)
        [HttpPut("{id}")]
        public async Task<IActionResult> Return(int id)
        {
            var loan = await _context.Loans
                .Include(l => l.Book)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (loan == null)
                return NotFound(new { status = "error", message = "Data peminjaman tidak ditemukan" });

            if (loan.Status == "returned")
                return BadRequest(new { status = "error", message = "Buku sudah dikembalikan" });

            loan.Status = "returned";
            loan.ReturnDate = DateOnly.FromDateTime(DateTime.Today);
            loan.UpdatedAt = DateTime.UtcNow;
            loan.Book.Stock += 1;

            await _context.SaveChangesAsync();
            return Ok(new { status = "success", message = "Buku berhasil dikembalikan", data = loan });
        }

        // DELETE: api/loans/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var loan = await _context.Loans.FindAsync(id);
            if (loan == null)
                return NotFound(new { status = "error", message = "Data peminjaman tidak ditemukan" });

            _context.Loans.Remove(loan);
            await _context.SaveChangesAsync();
            return Ok(new { status = "success", message = "Data peminjaman berhasil dihapus" });
        }
    }
}