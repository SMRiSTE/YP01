using Microsoft.EntityFrameworkCore;
using ReadWriteApp.Data;
using ReadWriteApp.Models;

namespace ReadWriteApp.Services;

public class AdminService
{
    private readonly AppDbContext _db;
    public AdminService(AppDbContext db) => _db = db;

    public async Task<List<Complaint>> GetPendingComplaintsAsync()
        => await _db.Complaints
            .Where(c => c.Status == ComplaintStatus.Pending)
            .Include(c => c.Reporter).Include(c => c.Book)
            .Include(c => c.Author).Include(c => c.Review)
            .OrderByDescending(c => c.CreatedAt).ToListAsync();

    public async Task ResolveComplaintAsync(int id, bool accept)
    {
        var c = await _db.Complaints
            .Include(c => c.Book).Include(c => c.Author).Include(c => c.Review)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (c == null) return;
        c.Status = accept ? ComplaintStatus.Accepted : ComplaintStatus.Rejected;
        if (accept)
        {
            if (c.Type == ComplaintType.Book && c.Book != null)
            { c.Book.IsFrozen = true; c.Book.FreezeReason = c.Reason; }
            else if (c.Type == ComplaintType.Review && c.Review != null)
            { c.Review.IsFrozen = true; c.Review.FreezeReason = c.Reason; }
            else if (c.Type == ComplaintType.Author && c.Author != null)
            { c.Author.IsFrozen = true; c.Author.FreezeReason = c.Reason; }
        }
        await _db.SaveChangesAsync();
    }

    public async Task<List<FreezeDispute>> GetPendingDisputesAsync()
        => await _db.FreezeDisputes
            .Where(d => d.Status == ApplicationStatus.Pending)
            .Include(d => d.User).Include(d => d.Book).Include(d => d.Review)
            .OrderByDescending(d => d.CreatedAt).ToListAsync();

    public async Task ResolveDisputeAsync(int id, bool accept)
    {
        var d = await _db.FreezeDisputes
            .Include(d => d.Book).Include(d => d.Review).Include(d => d.User)
            .FirstOrDefaultAsync(d => d.Id == id);
        if (d == null) return;
        d.Status = accept ? ApplicationStatus.Accepted : ApplicationStatus.Rejected;
        if (accept)
        {
            if (d.Type == DisputeType.Book && d.Book != null)
            { d.Book.IsFrozen = false; d.Book.FreezeReason = null; }
            else if (d.Type == DisputeType.Review && d.Review != null)
            { d.Review.IsFrozen = false; d.Review.FreezeReason = null; }
            else if (d.Type == DisputeType.Account)
            { d.User.IsFrozen = false; d.User.FreezeReason = null; }
        }
        await _db.SaveChangesAsync();
    }

    public async Task<List<AuthorApplication>> GetPendingApplicationsAsync()
        => await _db.AuthorApplications
            .Where(a => a.Status == ApplicationStatus.Pending)
            .Include(a => a.User)
            .OrderByDescending(a => a.CreatedAt).ToListAsync();

    public async Task ResolveApplicationAsync(int id, bool accept)
    {
        var app = await _db.AuthorApplications.Include(a => a.User).FirstOrDefaultAsync(a => a.Id == id);
        if (app == null) return;
        app.Status = accept ? ApplicationStatus.Accepted : ApplicationStatus.Rejected;
        if (accept) app.User.Role = UserRole.Author;
        await _db.SaveChangesAsync();
    }

    public async Task<List<User>> GetAllUsersAsync()
        => await _db.Users.OrderBy(u => u.DisplayName).ToListAsync();

    public async Task ChangeRoleAsync(int userId, UserRole role)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user != null) { user.Role = role; await _db.SaveChangesAsync(); }
    }

    public async Task ChangePasswordAsync(int userId, string newPasswordHash)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user != null) { user.PasswordHash = newPasswordHash; await _db.SaveChangesAsync(); }
    }

    public async Task FreezeUserAsync(int userId, string reason)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user != null) { user.IsFrozen = true; user.FreezeReason = reason; await _db.SaveChangesAsync(); }
    }

    public async Task FreezeBookAsync(int bookId, string reason)
    {
        var book = await _db.Books.FindAsync(bookId);
        if (book != null) { book.IsFrozen = true; book.FreezeReason = reason; await _db.SaveChangesAsync(); }
    }

    public async Task FreezeReviewAsync(int reviewId, string reason)
    {
        var review = await _db.Reviews.FindAsync(reviewId);
        if (review != null) { review.IsFrozen = true; review.FreezeReason = reason; await _db.SaveChangesAsync(); }
    }

    public async Task<List<Book>> GetFrozenBooksAsync()
        => await _db.Books.Where(b => b.IsFrozen).Include(b => b.Author).OrderBy(b => b.Title).ToListAsync();

    public async Task<List<Review>> GetFrozenReviewsAsync()
        => await _db.Reviews.Where(r => r.IsFrozen).Include(r => r.User).Include(r => r.Book).OrderByDescending(r => r.CreatedAt).ToListAsync();

    public async Task<List<User>> GetFrozenUsersAsync()
        => await _db.Users.Where(u => u.IsFrozen).OrderBy(u => u.DisplayName).ToListAsync();

    public async Task UnfreezeBookAsync(int bookId)
    {
        var book = await _db.Books.FindAsync(bookId);
        if (book != null) { book.IsFrozen = false; book.FreezeReason = null; await _db.SaveChangesAsync(); }
    }

    public async Task UnfreezeReviewAsync(int reviewId)
    {
        var review = await _db.Reviews.FindAsync(reviewId);
        if (review != null) { review.IsFrozen = false; review.FreezeReason = null; await _db.SaveChangesAsync(); }
    }

    public async Task UnfreezeUserAsync(int userId)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user != null) { user.IsFrozen = false; user.FreezeReason = null; await _db.SaveChangesAsync(); }
    }
}
