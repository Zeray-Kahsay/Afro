using Afro.API.src.Modules.Listings.Domain;

namespace Afro.API.src.Infrastructure.Seed;

public static class PropertyTypeSeedData
{
    public static readonly Guid HouseId = Guid.Parse("a1000000-0000-0000-0000-000000000001");

    public static readonly Guid ApartmentId = Guid.Parse("a1000000-0000-0000-0000-000000000002");

    public static readonly Guid GuestHouseId = Guid.Parse("a1000000-0000-0000-0000-000000000003");
    public static readonly Guid CommercialId = Guid.Parse("a1000000-0000-0000-0000-000000000004");
    public static readonly Guid LandId = Guid.Parse("a1000000-0000-0000-0000-000000000005");

    public static readonly PropertyType[] All = [

        PropertyType.CreateSeed(HouseId, "HOUSE", "House", "Standalone residential house.", 1),
        PropertyType.CreateSeed(ApartmentId, "APARTMENT", "Apartment", "Residential apartment unit.", 2),
        PropertyType.CreateSeed(GuestHouseId, "GUEST_HOUSE", "Guest House", "Guest house or short-stay accomodation.", 3),
        PropertyType.CreateSeed(CommercialId, "COMMERCIAL", "Commercial", "Commercial property for business purposes.", 4),
        PropertyType.CreateSeed(LandId, "LAND", "Land", "Land available for sale or rent.", 5)

       
    ];

}
