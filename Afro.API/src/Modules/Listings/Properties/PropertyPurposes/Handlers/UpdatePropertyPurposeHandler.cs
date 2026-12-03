using Afro.API.src.BuildingBlocks.Results;
using Afro.API.src.Infrastructure.Persistence;
using Afro.API.src.Modules.Listings.Constants;
using Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Commands;
using Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Handlers;

public sealed class UpdatePropertyPurposeHandler(AppDbContext dbContext)
{
    public async Task<Result<PropertyPurposeResponse>> HandleAsync(
        Guid id,
        UpdatePropertyPurposeCommand command,
        CancellationToken ct
    )
    {
        var propertyPurpose = await dbContext.PropertyPurposes.FirstOrDefaultAsync(x => x.Id == id, ct);

        if (propertyPurpose is null)
        {
            return Result<PropertyPurposeResponse>.Failure(ListingErrors.PropertyPurposeNotFound);
        }

        propertyPurpose.Update(
            command.Name,
            command.Description,
            command.DisplayOrder
        );

        await dbContext.SaveChangesAsync(ct);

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
