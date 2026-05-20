using Microsoft.EntityFrameworkCore;
using ReadWriteApp.Models;

namespace ReadWriteApp.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<BookGenre> BookGenres => Set<BookGenre>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<ReadingListItem> ReadingListItems => Set<ReadingListItem>();
    public DbSet<Complaint> Complaints => Set<Complaint>();
    public DbSet<AuthorApplication> AuthorApplications => Set<AuthorApplication>();
    public DbSet<FreezeDispute> FreezeDisputes => Set<FreezeDispute>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=readwriteapp.db");

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<BookGenre>().HasKey(bg => new { bg.BookId, bg.GenreId });

        builder.Entity<Book>()
            .HasOne(b => b.Author).WithMany(u => u.Books)
            .HasForeignKey(b => b.AuthorId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Review>()
            .HasOne(r => r.User).WithMany(u => u.Reviews)
            .HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Complaint>()
            .HasOne(c => c.Reporter).WithMany(u => u.ReportedComplaints)
            .HasForeignKey(c => c.ReporterId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Complaint>()
            .HasOne(c => c.Author).WithMany()
            .HasForeignKey(c => c.AuthorId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<FreezeDispute>()
            .HasOne(d => d.User).WithMany(u => u.FreezeDisputes)
            .HasForeignKey(d => d.UserId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<AuthorApplication>()
            .HasOne(a => a.User).WithOne(u => u.AuthorApplication)
            .HasForeignKey<AuthorApplication>(a => a.UserId).OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ReadingListItem>()
            .HasOne(i => i.User).WithMany(u => u.ReadingListItems)
            .HasForeignKey(i => i.UserId).OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Фантастика" },
            new Genre { Id = 2, Name = "Фэнтези" },
            new Genre { Id = 3, Name = "Детектив" },
            new Genre { Id = 4, Name = "Роман" },
            new Genre { Id = 5, Name = "Приключения" },
            new Genre { Id = 6, Name = "Ужасы" },
            new Genre { Id = 7, Name = "Поэзия" },
            new Genre { Id = 8, Name = "Биография" },
            new Genre { Id = 9, Name = "Научпоп" },
            new Genre { Id = 10, Name = "Юмор" }
        );
    }
}
