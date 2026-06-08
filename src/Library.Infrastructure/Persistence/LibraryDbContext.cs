using Library.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Persistence;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Book> Books { get; set; } = null!;
    public DbSet<BorrowRecord> BorrowRecords { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(u =>
        {
            u.HasKey(x => x.Id);
            u.Property(x => x.UserName).IsRequired().HasMaxLength(200);
            u.Property(x => x.Role).HasMaxLength(100);
        });

        modelBuilder.Entity<Book>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Title).IsRequired().HasMaxLength(250);
            b.Property(x => x.TotalCopies).IsRequired();
            b.Property(x => x.CopiesAvailable).IsRequired();
            b.Property(x => x.RowVersion).IsRowVersion().IsConcurrencyToken();
        });

        modelBuilder.Entity<BorrowRecord>(r =>
        {
            r.HasKey(x => x.Id);
            r.Property(x => x.BorrowedAt).IsRequired();
            r.Property(x => x.DueAt).IsRequired();
        });
    }
}