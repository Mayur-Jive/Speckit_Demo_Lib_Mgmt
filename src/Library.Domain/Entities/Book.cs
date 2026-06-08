namespace Library.Domain.Entities;

public class Book
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string? Author { get; set; }
    public int TotalCopies { get; set; }
    public int CopiesAvailable { get; set; }
    // RowVersion reserved for EF concurrency if implemented later
    public byte[]? RowVersion { get; set; }
}