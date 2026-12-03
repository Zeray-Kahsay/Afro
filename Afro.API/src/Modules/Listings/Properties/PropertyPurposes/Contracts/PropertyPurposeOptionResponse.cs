namespace Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Contracts;

public sealed record PropertyPurposeOptionResponse(
    Guid Id,
    string Code,
    string Name,
    int DisplayOrder
);


