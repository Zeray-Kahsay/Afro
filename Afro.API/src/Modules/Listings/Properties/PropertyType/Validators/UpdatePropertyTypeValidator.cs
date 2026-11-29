using Afro.API.src.Modules.Listings.Properties.PropertyType.Commands;
using FluentValidation;

namespace Afro.API.src.Modules.Listings.Properties.PropertyType.Validators;

public sealed class UpdatePropertyTypeValidator : AbstractValidator<UpdatePropertyTypeCommand>
{
    public UpdatePropertyTypeValidator()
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
