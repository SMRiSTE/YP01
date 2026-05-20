namespace ReadWriteApp.Models;

public enum UserRole { Reader, Author, Admin }

public class User
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Reader;
    public bool IsFrozen { get; set; }
    public string? FreezeReason { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Book> Books { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
    public ICollection<ReadingListItem> ReadingListItems { get; set; } = [];
    public ICollection<Complaint> ReportedComplaints { get; set; } = [];
    public AuthorApplication? AuthorApplication { get; set; }
    public ICollection<FreezeDispute> FreezeDisputes { get; set; } = [];
}
