using Afro.API.src.BuildingBlocks.Results;
using Afro.API.src.Infrastructure.Persistence;
using Afro.API.src.Modules.Listings.Constants;
using Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Contracts;
using Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Queries;
using Microsoft.EntityFrameworkCore;

namespace Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Handlers;

public sealed class GetPropertyPurposeHandler(AppDbContext dbContext)
{
    public async Task<Result<PropertyPurposeResponse>> HandleAsync(
    GetPropertyPurposeQuery query,
    CancellationToken ct)
    {
        var propertyPurpose = await dbContext.PropertyPurposes
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == query.Id, ct);

        if (propertyPurpose is null)
        {
            return Result<PropertyPurposeResponse>.Failure(
                ListingErrors.PropertyPurposeNotFound);
        }

        var response = new PropertyPurposeResponse(
            propertyPurpose.Id,
            propertyPurpose.Code,
            propertyPurpose.Name,
            propertyPurpose.Description,
            propertyPurpose.IsActive,
            propertyPurpose.DisplayOrder,
            propertyPurpose.CreatedAtUtc,
            propertyPurpose.UpdatedAtUtc);

        return Result<PropertyPurposeResponse>.Success(response);
    }

}
