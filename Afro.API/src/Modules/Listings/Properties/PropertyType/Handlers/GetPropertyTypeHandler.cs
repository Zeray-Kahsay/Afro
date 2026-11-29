using Afro.API.src.BuildingBlocks.Results;
using Afro.API.src.Infrastructure.Persistence;
using Afro.API.src.Modules.Listings.Constants;
using Afro.API.src.Modules.Listings.Properties.PropertyType.Contracts;
using Afro.API.src.Modules.Listings.Properties.PropertyType.Queries;
using Microsoft.EntityFrameworkCore;

namespace Afro.API.src.Modules.Listings.Properties.PropertyType.Handlers;

public sealed class GetPropertyTypeHandler(AppDbContext dbContext)
{
    public async Task<Result<PropertyTypeResponse>> HandleAsync(
        GetPropertyTypeQuery query,
        CancellationToken ct)
    {
        var propertyType = await dbContext.PropertyTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == query.Id, ct);

        if (propertyType is null)
        {
            return Result<PropertyTypeResponse>.Failure(
                ListingErrors.PropertyTypeNotFound
            );
        }

        var response = new PropertyTypeResponse(
            propertyType.Id,
            propertyType.Code,
            propertyType.Name,
            propertyType.Description,
            propertyType.IsActive,
            propertyType.DisplayOrder,
            propertyType.CreatedAtUtc,
            propertyType.UpdatedAtUtc
        );

        return Result<PropertyTypeResponse>.Success(response);
    }

}
