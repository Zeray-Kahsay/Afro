using FluentValidation;

namespace Afro.API.src.Modules.Listings.Properties.SearchProperties;

public sealed class SearchPropertiesValidator : AbstractValidator<SearchPropertiesQuery>
{
    public SearchPropertiesValidator()
    {
        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(x => x.MinPrice)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MinPrice.HasValue);

        RuleFor(x => x.MaxPrice)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MaxPrice.HasValue);

        RuleFor(x => x.MaxPrice)
            .GreaterThanOrEqualTo(x => x.MinPrice!.Value)
            .When(x => x.MinPrice.HasValue && x.MaxPrice.HasValue);

        RuleFor(x => x.CursorCreateAtUtc)
            .NotNull()
            .When(x => x.CursorId.HasValue);

        RuleFor(x => x.CursorId)
            .NotNull()
            .When(x => x.CursorCreateAtUtc.HasValue);
    }

}
