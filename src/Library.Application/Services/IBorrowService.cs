namespace Library.Application.Services;

public interface IBorrowService
{
    Task<Guid> BorrowAsync(Guid userId, Guid bookId, CancellationToken cancellationToken = default);
    Task ReturnAsync(Guid userId, Guid bookId, CancellationToken cancellationToken = default);
}