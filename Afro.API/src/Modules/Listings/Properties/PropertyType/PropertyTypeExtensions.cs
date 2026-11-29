using Afro.API.src.Modules.Listings.Properties.PropertyType.Contracts;

namespace Afro.API.src.Modules.Listings.Properties.PropertyType;

public static class PropertyTypeExtensions
{
    public static PropertyTypeResponse MapToResponse (this Domain.PropertyType propertyType )
    {
        return new PropertyTypeResponse(
            propertyType.Id,
            propertyType.Code,
            propertyType.Name,
            propertyType.Description,
            propertyType.IsActive,
            propertyType.DisplayOrder,
            propertyType.CreatedAtUtc,
            propertyType.UpdatedAtUtc
        );
    }
}
