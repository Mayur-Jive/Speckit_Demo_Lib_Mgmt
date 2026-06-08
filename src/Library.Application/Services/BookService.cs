using Library.Application.Interfaces;
using Library.Domain.Entities;

namespace Library.Application.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<Book> CreateAsync(string title, string? author, int totalCopies, CancellationToken cancellationToken = default)
    {
        if (totalCopies <= 0) throw new ArgumentException("Total copies must be greater than zero.", nameof(totalCopies));

        var book = new Book
        {
            Title = title,
            Author = author,
            TotalCopies = totalCopies,
            CopiesAvailable = totalCopies
        };

        await _bookRepository.UpdateAsync(book, cancellationToken);
        return book;
    }

    public Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _bookRepository.GetByIdAsync(id, cancellationToken);

    public async Task<Book> UpdateAsync(Guid id, string title, string? author, int totalCopies, CancellationToken cancellationToken = default)
    {
        if (totalCopies <= 0) throw new ArgumentException("Total copies must be greater than zero.", nameof(totalCopies));

        var book = await _bookRepository.GetByIdAsync(id, cancellationToken);
        if (book == null) throw new InvalidOperationException("Book not found.");

        // adjust available copies relative to change in total copies
        var delta = totalCopies - book.TotalCopies;
        book.TotalCopies = totalCopies;
        book.Title = title;
        book.Author = author;

        // If total copies reduced, ensure CopiesAvailable doesn't exceed TotalCopies
        book.CopiesAvailable = Math.Max(0, book.CopiesAvailable + delta);
        if (book.CopiesAvailable > book.TotalCopies) book.CopiesAvailable = book.TotalCopies;

        await _bookRepository.UpdateAsync(book, cancellationToken);
        return book;
    }
}