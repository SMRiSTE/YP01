namespace ReadWriteApp.Models;

public enum ApplicationStatus { Pending, Accepted, Rejected }

public class AuthorApplication
{
    public int Id { get; set; }
    public string Message { get; set; } = string.Empty;
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int UserId { get; set; }
    public User User { get; set; } = null!;
}
