using Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Commands;
using FluentValidation;

namespace Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Validators;

public sealed class UpdatePropertyPurposeValidator : AbstractValidator<UpdatePropertyPurposeCommand>
{
    public UpdatePropertyPurposeValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Description)
            .MaximumLength(500);

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0);
    }
}
