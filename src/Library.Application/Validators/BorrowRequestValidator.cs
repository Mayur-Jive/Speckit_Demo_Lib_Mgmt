using FluentValidation;
using Library.Application.Dto;

namespace Library.Application.Validators;

public class BorrowRequestValidator : AbstractValidator<BorrowRequest>
{
    public BorrowRequestValidator()
    {
        RuleFor(x => x.BookId).NotEqual(Guid.Empty);
    }
}