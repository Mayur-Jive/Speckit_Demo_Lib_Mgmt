using Library.Application.Interfaces;
using Library.Domain.Entities;

namespace Library.Application.Services;

public class BorrowService : IBorrowService
{
    private readonly IUserRepository _userRepository;
    private readonly IBookRepository _bookRepository;
    private readonly IBorrowRepository _borrowRepository;

    // default loan period; can be moved to config later
    private const int LoanDays = 14;

    public BorrowService(
        IUserRepository userRepository,
        IBookRepository bookRepository,
        IBorrowRepository borrowRepository)
    {
        _userRepository = userRepository;
        _bookRepository = bookRepository;
        _borrowRepository = borrowRepository;
    }

    public async Task<Guid> BorrowAsync(Guid userId, Guid bookId, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user == null)
            throw new InvalidOperationException("User not found.");

        var book = await _bookRepository.GetByIdAsync(bookId, cancellationToken);
        if (book == null)
            throw new InvalidOperationException("Book not found.");

        if (book.CopiesAvailable <= 0)
            throw new InvalidOperationException("No available copies for this book.");

        // create borrow record
        var now = DateTime.UtcNow;
        var record = new BorrowRecord
        {
            UserId = userId,
            BookId = bookId,
            BorrowedAt = now,
            DueAt = now.AddDays(LoanDays)
        };

        // update book availability
        book.CopiesAvailable -= 1;

        // persist (repositories may implement EF transaction on their side)
        await _borrowRepository.AddAsync(record, cancellationToken);
        await _bookRepository.UpdateAsync(book, cancellationToken);

        return record.Id;
    }

    public async Task ReturnAsync(Guid userId, Guid bookId, CancellationToken cancellationToken = default)
    {
        var record = await _borrowRepository.GetActiveBorrowAsync(userId, bookId, cancellationToken);
        if (record == null)
            throw new InvalidOperationException("Active borrow record not found for this user and book.");

        var book = await _bookRepository.GetByIdAsync(bookId, cancellationToken);
        if (book == null)
            throw new InvalidOperationException("Book not found.");

        record.ReturnedAt = DateTime.UtcNow;
        book.CopiesAvailable += 1;

        await _borrowRepository.UpdateAsync(record, cancellationToken);
        await _bookRepository.UpdateAsync(book, cancellationToken);
    }
}