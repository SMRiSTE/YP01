using ReadWriteApp.Data;
using ReadWriteApp.Models;

namespace ReadWriteApp.Services;

public class ComplaintService
{
    private readonly AppDbContext _db;
    public ComplaintService(AppDbContext db) => _db = db;

    public async Task ReportBookAsync(int bookId, int reporterId, string reason)
    {
        _db.Complaints.Add(new Complaint { Type = ComplaintType.Book, BookId = bookId, ReporterId = reporterId, Reason = reason });
        await _db.SaveChangesAsync();
    }

    public async Task ReportAuthorAsync(int authorId, int reporterId, string reason)
    {
        _db.Complaints.Add(new Complaint { Type = ComplaintType.Author, AuthorId = authorId, ReporterId = reporterId, Reason = reason });
        await _db.SaveChangesAsync();
    }

    public async Task ReportReviewAsync(int reviewId, int reporterId, string reason)
    {
        _db.Complaints.Add(new Complaint { Type = ComplaintType.Review, ReviewId = reviewId, ReporterId = reporterId, Reason = reason });
        await _db.SaveChangesAsync();
    }

    public async Task DisputeBookFreezeAsync(int bookId, int userId, string reason)
    {
        _db.FreezeDisputes.Add(new FreezeDispute { Type = DisputeType.Book, BookId = bookId, UserId = userId, Reason = reason });
        await _db.SaveChangesAsync();
    }

    public async Task DisputeAccountFreezeAsync(int userId, string reason)
    {
        _db.FreezeDisputes.Add(new FreezeDispute { Type = DisputeType.Account, UserId = userId, Reason = reason });
        await _db.SaveChangesAsync();
    }

    public async Task ApplyForAuthorAsync(int userId, string message)
    {
        _db.AuthorApplications.Add(new AuthorApplication { UserId = userId, Message = message });
        await _db.SaveChangesAsync();
    }
}
