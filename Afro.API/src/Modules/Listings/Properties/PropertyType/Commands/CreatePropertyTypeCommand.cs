namespace Afro.API.src.Modules.Listings.Properties.PropertyType.Commands;

public record CreatePropertyTypeCommand(
    string Code,
    string Name,
    string? Description,
    int DisplayOrder
);

