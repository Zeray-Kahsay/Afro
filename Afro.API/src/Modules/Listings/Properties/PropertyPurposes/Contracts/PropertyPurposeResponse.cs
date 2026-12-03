namespace Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Contracts;

public sealed record PropertyPurposeResponse(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    bool IsActive,
    int DisplayOrder,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc
);

