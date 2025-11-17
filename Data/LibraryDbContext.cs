using Microsoft.EntityFrameworkCore;
using LibraryManagementApi.Models;

namespace LibraryManagementApi.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

    public DbSet<Book> Books { get; set; } = null!;
    public DbSet<Member> Members { get; set; } = null!;
    public DbSet<BorrowRecord> BorrowRecords { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // explicit PKs 
        modelBuilder.Entity<Book>().HasKey(b => b.BookId);
        modelBuilder.Entity<Member>().HasKey(m => m.MemberId);
        modelBuilder.Entity<BorrowRecord>().HasKey(br => br.BorrowId);

        // relationships
        modelBuilder.Entity<BorrowRecord>()
            .HasOne(br => br.Book)
            .WithMany()
            .HasForeignKey(br => br.BookId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BorrowRecord>()
            .HasOne(br => br.Member)
            .WithMany()
            .HasForeignKey(br => br.MemberId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
