namespace ReadWriteApp.Models;

public class Review
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public int Rating { get; set; }
    public bool IsFrozen { get; set; }
    public string? FreezeReason { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public ICollection<Complaint> Complaints { get; set; } = [];
    public ICollection<FreezeDispute> FreezeDisputes { get; set; } = [];
}
