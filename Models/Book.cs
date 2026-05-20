namespace ReadWriteApp.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? CoverImagePath { get; set; }
    public bool IsFrozen { get; set; }
    public string? FreezeReason { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int AuthorId { get; set; }
    public User Author { get; set; } = null!;

    public ICollection<BookGenre> BookGenres { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
    public ICollection<ReadingListItem> ReadingListItems { get; set; } = [];
    public ICollection<Complaint> Complaints { get; set; } = [];
    public ICollection<FreezeDispute> FreezeDisputes { get; set; } = [];

    public double AverageRating => Reviews.Count > 0 ? Reviews.Average(r => r.Rating) : 0;
}
