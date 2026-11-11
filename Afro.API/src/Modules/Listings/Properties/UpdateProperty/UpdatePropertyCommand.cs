using Afro.API.src.Modules.Listings.Domain;

namespace Afro.API.src.Modules.Listings.Properties.UpdateProperty;

public sealed record UpdatePropertyCommand(
    Guid OwnerId,
    string Title,
    string Description,
    decimal Price,
    Guid PropertyPurposeId,
    Guid PropertyTypeId,
    int? Bedrooms,
    int? Bathrooms,
    decimal? Area,
    string Country,
    string City,
    string? AddressLine
);



