namespace Library.Api.Dto;

public record CreateBookRequest(string Title, string? Author, int TotalCopies);
public record UpdateBookRequest(string Title, string? Author, int TotalCopies);
public record BookResponse(Guid Id, string Title, string? Author, int TotalCopies, int CopiesAvailable);