using Microsoft.EntityFrameworkCore;
using HexagonalLibraryProject.Domain.Entities;

namespace HexagonalLibraryProject.Persistence.EFData;

public class LibraryContext : DbContext
{
    public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

    public DbSet<Author> Authors { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<BookTag> BookTags { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Author Configuration
        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(a => a.LastName).IsRequired().HasMaxLength(100);
        });

        // Book Configuration
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.Property(b => b.Title).IsRequired().HasMaxLength(200);
            entity.Property(b => b.Price).HasPrecision(18, 2);
            entity.HasOne(b => b.Author)
                  .WithMany(a => a.Books)
                  .HasForeignKey(b => b.AuthorId);
        });

        // Tag Configuration
        modelBuilder.Entity<Tag>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.TagName).IsRequired().HasMaxLength(50);
        });

        // BookTag Configuration (Many-to-Many)
        modelBuilder.Entity<BookTag>(entity =>
        {
            entity.HasKey(bt => bt.Id);
            entity.HasOne(bt => bt.Book)
                  .WithMany(b => b.BookTags)
                  .HasForeignKey(bt => bt.BookId);
            entity.HasOne(bt => bt.Tag)
                  .WithMany(t => t.BookTags)
                  .HasForeignKey(bt => bt.TagId);
        });
    }
}

