using Library.Application.Interfaces;
using Library.Domain.Entities;
using Library.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories;

public class BorrowRepository : IBorrowRepository
{
    private readonly LibraryDbContext _db;

    public BorrowRepository(LibraryDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(BorrowRecord record, CancellationToken cancellationToken = default)
    {
        await _db.BorrowRecords.AddAsync(record, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<BorrowRecord?> GetActiveBorrowAsync(Guid userId, Guid bookId, CancellationToken cancellationToken = default)
    {
        return await _db.BorrowRecords
            .AsTracking()
            .FirstOrDefaultAsync(r => r.UserId == userId && r.BookId == bookId && r.ReturnedAt == null, cancellationToken);
    }

    public async Task UpdateAsync(BorrowRecord record, CancellationToken cancellationToken = default)
    {
        _db.BorrowRecords.Update(record);
        await _db.SaveChangesAsync(cancellationToken);
    }
}