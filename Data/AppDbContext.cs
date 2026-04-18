using Microsoft.EntityFrameworkCore;
using PerpustakaanAPI.Models;

namespace PerpustakaanAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Loan> Loans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Table names
            modelBuilder.Entity<Author>().ToTable("authors");
            modelBuilder.Entity<Book>().ToTable("books");
            modelBuilder.Entity<Loan>().ToTable("loans");

            // Author config
            modelBuilder.Entity<Author>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Name).HasColumnName("name").IsRequired();
                entity.Property(e => e.Nationality).HasColumnName("nationality");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            });

            // Book config
            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Title).HasColumnName("title").IsRequired();
                entity.Property(e => e.AuthorId).HasColumnName("author_id");
                entity.Property(e => e.Genre).HasColumnName("genre");
                entity.Property(e => e.Stock).HasColumnName("stock");
                entity.Property(e => e.PublishedYear).HasColumnName("published_year");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");

                // Relasi Book -> Author
                entity.HasOne(e => e.Author)
                      .WithMany(a => a.Books)
                      .HasForeignKey(e => e.AuthorId);
            });

            // Loan config
            modelBuilder.Entity<Loan>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.BookId).HasColumnName("book_id");
                entity.Property(e => e.BorrowerName).HasColumnName("borrower_name").IsRequired();
                entity.Property(e => e.LoanDate).HasColumnName("loan_date");
                entity.Property(e => e.ReturnDate).HasColumnName("return_date");
                entity.Property(e => e.Status).HasColumnName("status");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");

                // Relasi Loan -> Book
                entity.HasOne(e => e.Book)
                      .WithMany(b => b.Loans)
                      .HasForeignKey(e => e.BookId);
            });
        }
    }
}