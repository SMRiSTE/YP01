namespace ReadWriteApp.Models;

public enum ReadingListType { Reading, Planned, Completed, Abandoned }

public class ReadingListItem
{
    public int Id { get; set; }
    public ReadingListType ListType { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
}
