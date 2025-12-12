using Book_Shop_API.DTOs.Requests;
using FluentValidation;

namespace Book_Shop_API.Validations
{
    public class AuthorCreateRequestValidator : AbstractValidator<AuthorCreateRequest>
    {
        public AuthorCreateRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required")
                .MaximumLength(100).WithMessage("Name must not exceed 100 characters");
        }
    }

    public class AuthorUpdateRequestValidator : AbstractValidator<AuthorUpdateRequest>
    {
        public AuthorUpdateRequestValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Invalid Author ID");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required")
                .MaximumLength(100).WithMessage("Name must not exceed 100 characters");
        }
    }
}
