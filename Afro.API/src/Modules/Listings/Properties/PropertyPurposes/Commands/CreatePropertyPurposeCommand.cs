namespace Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Commands;

public sealed record CreatePropertyPurposeCommand(
    string Code,
    string Name,
    string? Description,
    int DisplayOrder
);

