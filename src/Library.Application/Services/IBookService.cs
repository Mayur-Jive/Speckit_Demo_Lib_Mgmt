using Library.Domain.Entities;

namespace Library.Application.Services;

public interface IBookService
{
    Task<Book> CreateAsync(string title, string? author, int totalCopies, CancellationToken cancellationToken = default);
    Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Book> UpdateAsync(Guid id, string title, string? author, int totalCopies, CancellationToken cancellationToken = default);
}