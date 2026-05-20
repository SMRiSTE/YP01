using Microsoft.EntityFrameworkCore;
using ReadWriteApp.Data;
using ReadWriteApp.Models;

namespace ReadWriteApp.Services;

public class ReadingListService
{
    private readonly AppDbContext _db;
    public ReadingListService(AppDbContext db) => _db = db;

    public async Task<List<Book>> GetListAsync(int userId, ReadingListType type, string? search = null, string sort = "title", List<int>? genreIds = null)
    {
        var query = _db.ReadingListItems
            .Where(i => i.UserId == userId && i.ListType == type)
            .Include(i => i.Book).ThenInclude(b => b.Author)
            .Include(i => i.Book).ThenInclude(b => b.Reviews)
            .Include(i => i.Book).ThenInclude(b => b.BookGenres).ThenInclude(bg => bg.Genre)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(i => i.Book.Title.Contains(search) || i.Book.Author.DisplayName.Contains(search));

        if (genreIds != null && genreIds.Count > 0)
            query = query.Where(i => i.Book.BookGenres.Any(bg => genreIds.Contains(bg.GenreId)));

        var items = await query.ToListAsync();
        var books = items.Select(i => i.Book).ToList();
        return sort == "rating"
            ? books.OrderByDescending(b => b.AverageRating).ToList()
            : books.OrderBy(b => b.Title).ToList();
    }

    public async Task<ReadingListType?> GetBookListTypeAsync(int userId, int bookId)
    {
        var item = await _db.ReadingListItems.FirstOrDefaultAsync(i => i.UserId == userId && i.BookId == bookId);
        return item?.ListType;
    }

    public async Task AddOrMoveAsync(int userId, int bookId, ReadingListType type)
    {
        var existing = await _db.ReadingListItems.FirstOrDefaultAsync(i => i.UserId == userId && i.BookId == bookId);
        if (existing != null)
            existing.ListType = type;
        else
            _db.ReadingListItems.Add(new ReadingListItem { UserId = userId, BookId = bookId, ListType = type });
        await _db.SaveChangesAsync();
    }

    public async Task<Dictionary<int, ReadingListType>> GetBookStatusesAsync(int userId)
        => await _db.ReadingListItems
            .Where(i => i.UserId == userId)
            .ToDictionaryAsync(i => i.BookId, i => i.ListType);

    public async Task RemoveAsync(int userId, int bookId)
    {
        var item = await _db.ReadingListItems.FirstOrDefaultAsync(i => i.UserId == userId && i.BookId == bookId);
        if (item != null) { _db.ReadingListItems.Remove(item); await _db.SaveChangesAsync(); }
    }
}
