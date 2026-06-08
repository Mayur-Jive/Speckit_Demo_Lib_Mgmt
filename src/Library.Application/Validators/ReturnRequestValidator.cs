using FluentValidation;
using Library.Application.Dto;

namespace Library.Application.Validators;

public class ReturnRequestValidator : AbstractValidator<ReturnRequest>
{
    public ReturnRequestValidator()
    {
        RuleFor(x => x.BookId).NotEqual(Guid.Empty);
    }
}