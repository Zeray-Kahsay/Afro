namespace Afro.API.src.Modules.Listings.Properties.PropertyType.Contracts;

public sealed record PropertyTypeResponse(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    bool IsActive,
    int DisplayOrder,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc
);

