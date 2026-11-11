using Afro.API.src.Modules.Listings.Domain;

namespace Afro.API.src.Modules.Listings.Properties;

public sealed record PropertyResponse(
    Guid Id,
    Guid OwnerId,
    string Title,
    string Description,
    decimal Price,
    PropertyConfigurationResponse PropertyPurpose,
    PropertyConfigurationResponse PropertyType,
    ListingStatus Status,
    string Country,
    string City
);



