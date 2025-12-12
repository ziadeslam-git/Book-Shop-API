using Book_Shop_API.DTOs.Requests;
using FluentValidation;

namespace Book_Shop_API.Validations
{
    public class PromotionCreateRequestValidator : AbstractValidator<PromotionCreateRequest>
    {
        public PromotionCreateRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required");

            RuleFor(x => x.DiscountPercent)
                .InclusiveBetween(1, 100).WithMessage("Discount Percent must be between 1 and 100");

            RuleFor(x => x.StartDate)
                .GreaterThanOrEqualTo(DateTime.UtcNow.Date).WithMessage("Start Date must be in the future or today");

            RuleFor(x => x.EndDate)
                .GreaterThan(x => x.StartDate).WithMessage("End Date must be after Start Date");
        }
    }

    public class PromotionUpdateRequestValidator : AbstractValidator<PromotionUpdateRequest>
    {
        public PromotionUpdateRequestValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Invalid Promotion ID");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required");

            RuleFor(x => x.DiscountPercent)
                .InclusiveBetween(1, 100).WithMessage("Discount Percent must be between 1 and 100");

            RuleFor(x => x.EndDate)
                .GreaterThan(x => x.StartDate).WithMessage("End Date must be after Start Date");
        }
    }
}
