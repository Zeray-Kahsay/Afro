namespace Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Commands;

public sealed record UpdatePropertyPurposeCommand(
    string Name,
    string? Description,
    int DisplayOrder
);

