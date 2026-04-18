namespace PerpustakaanAPI.Models
{
    public class Loan
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string BorrowerName { get; set; } = string.Empty;
        public DateOnly LoanDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
        public DateOnly? ReturnDate { get; set; }
        public string Status { get; set; } = "borrowed";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Book Book { get; set; } = null!;
    }
}