namespace ReadWriteApp.Models;

public enum ComplaintType { Book, Author, Review }
public enum ComplaintStatus { Pending, Accepted, Rejected }

public class Complaint
{
    public int Id { get; set; }
    public ComplaintType Type { get; set; }
    public string Reason { get; set; } = string.Empty;
    public ComplaintStatus Status { get; set; } = ComplaintStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int ReporterId { get; set; }
    public User Reporter { get; set; } = null!;

    public int? BookId { get; set; }
    public Book? Book { get; set; }

    public int? AuthorId { get; set; }
    public User? Author { get; set; }

    public int? ReviewId { get; set; }
    public Review? Review { get; set; }
}
