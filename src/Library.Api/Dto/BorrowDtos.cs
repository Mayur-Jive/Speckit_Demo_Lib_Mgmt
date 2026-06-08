namespace Library.Api.Dto;

public record BorrowRequest(Guid BookId);
public record ReturnRequest(Guid BookId);