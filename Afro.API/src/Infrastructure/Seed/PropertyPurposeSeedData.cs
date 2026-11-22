using Afro.API.src.Modules.Listings.Domain;

namespace Afro.API.src.Infrastructure.Seed;

public static class PropertyPurposeSeedData
{
    public static readonly Guid RentId = Guid.Parse("b1000000-0000-0000-0000-000000000001");

    public static readonly Guid SaleId = Guid.Parse("b1000000-0000-0000-0000-000000000002");

    public static readonly PropertyPurpose[] All = 
    [
        PropertyPurpose.CreateSeed(
            RentId,
            "RENT",
            "Rent",
            "Property available for rental.",
            1
        ),
        PropertyPurpose.CreateSeed(
            SaleId,
            "SALE",
            "Sale",
            "Property available for purchase.",
            2
        ),
    ];
}
