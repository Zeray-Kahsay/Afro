using Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Commands;
using FluentValidation;

namespace Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Validators;

public sealed class CreatePropertyPurposeValidator : AbstractValidator<CreatePropertyPurposeCommand>
{
    public CreatePropertyPurposeValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .MaximumLength(50)
            .Matches(@"^[a-zA-Z0-9_-]+$")
            .WithMessage(
                "Code may only contain letters, numbers, underscores, and hyphens.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Description)
            .MaximumLength(500);

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0);
    }
}
