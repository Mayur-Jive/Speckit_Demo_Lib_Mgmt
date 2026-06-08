namespace Library.Application.Dto;

public record CreateBookRequest(string Title, string? Author, int TotalCopies);