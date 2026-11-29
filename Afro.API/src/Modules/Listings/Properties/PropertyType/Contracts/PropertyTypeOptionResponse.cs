namespace Afro.API.src.Modules.Listings.Properties.PropertyType.Contracts;

public sealed record PropertyTypeOptionResponse(
    Guid Id,
    string Code,
    string Name,
    int DispalyOrder
);



