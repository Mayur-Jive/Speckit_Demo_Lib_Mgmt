using Library.Domain.Entities;

namespace Library.Application.Interfaces;

public interface IBorrowRepository
{
    Task AddAsync(BorrowRecord record, CancellationToken cancellationToken = default);
    Task<BorrowRecord?> GetActiveBorrowAsync(Guid userId, Guid bookId, CancellationToken cancellationToken = default);
    Task UpdateAsync(BorrowRecord record, CancellationToken cancellationToken = default);
}