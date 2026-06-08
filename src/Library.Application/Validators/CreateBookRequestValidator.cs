using FluentValidation;
using Library.Application.Dto;

namespace Library.Application.Validators;

public class CreateBookRequestValidator : AbstractValidator<CreateBookRequest>
{
    public CreateBookRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(250);
        RuleFor(x => x.TotalCopies).GreaterThan(0);
    }
}