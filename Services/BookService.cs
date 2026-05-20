using Microsoft.EntityFrameworkCore;
using ReadWriteApp.Data;
using ReadWriteApp.Models;

namespace ReadWriteApp.Services;

public class BookService
{
    private readonly AppDbContext _db;
    public BookService(AppDbContext db) => _db = db;

    public async Task<List<Book>> GetCatalogAsync(string? search = null, string sort = "title", List<int>? genreIds = null)
    {
        var query = _db.Books
            .Where(b => !b.IsFrozen)
            .Include(b => b.Author)
            .Include(b => b.BookGenres).ThenInclude(bg => bg.Genre)
            .Include(b => b.Reviews)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(b => b.Title.Contains(search) || b.Author.DisplayName.Contains(search));

        if (genreIds != null && genreIds.Count > 0)
            query = query.Where(b => b.BookGenres.Any(bg => genreIds.Contains(bg.GenreId)));

        var books = await query.ToListAsync();
        return sort == "rating"
            ? books.OrderByDescending(b => b.AverageRating).ToList()
            : books.OrderBy(b => b.Title).ToList();
    }

    public async Task<Book?> GetBookAsync(int id)
        => await _db.Books
            .Include(b => b.Author)
            .Include(b => b.BookGenres).ThenInclude(bg => bg.Genre)
            .Include(b => b.Reviews).ThenInclude(r => r.User)
            .FirstOrDefaultAsync(b => b.Id == id);

    public async Task<List<Book>> GetAuthorBooksAsync(int authorId)
        => await _db.Books
            .Where(b => b.AuthorId == authorId)
            .Include(b => b.BookGenres).ThenInclude(bg => bg.Genre)
            .Include(b => b.Reviews)
            .ToListAsync();

    public async Task<Book> CreateBookAsync(string title, string desc, string content, int authorId, List<int> genreIds, string? coverPath)
    {
        var book = new Book
        {
            Title = title, Description = desc, Content = content,
            AuthorId = authorId, CoverImagePath = coverPath
        };
        foreach (var gId in genreIds)
            book.BookGenres.Add(new BookGenre { GenreId = gId });
        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        return book;
    }

    public async Task UpdateBookAsync(Book book, string title, string desc, string content, List<int> genreIds, string? coverPath)
    {
        book.Title = title; book.Description = desc; book.Content = content;
        if (coverPath != null) book.CoverImagePath = coverPath;

        var existing = await _db.BookGenres.Where(bg => bg.BookId == book.Id).ToListAsync();
        _db.BookGenres.RemoveRange(existing);
        foreach (var gId in genreIds)
            _db.BookGenres.Add(new BookGenre { BookId = book.Id, GenreId = gId });

        await _db.SaveChangesAsync();
    }

    public async Task AddReviewAsync(int bookId, int userId, string text, int rating)
    {
        _db.Reviews.Add(new Review { BookId = bookId, UserId = userId, Text = text, Rating = rating });
        await _db.SaveChangesAsync();
    }

    public async Task<bool> UserHasReviewedAsync(int bookId, int userId)
        => await _db.Reviews.AnyAsync(r => r.BookId == bookId && r.UserId == userId);

    public async Task<List<Genre>> GetGenresAsync()
        => await _db.Genres.ToListAsync();
}
