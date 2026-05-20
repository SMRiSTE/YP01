namespace ReadWriteApp.Models;

public enum DisputeType { Book, Review, Account }

public class FreezeDispute
{
    public int Id { get; set; }
    public DisputeType Type { get; set; }
    public string Reason { get; set; } = string.Empty;
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int? BookId { get; set; }
    public Book? Book { get; set; }

    public int? ReviewId { get; set; }
    public Review? Review { get; set; }
}
