using Afro.API.src.BuildingBlocks.Results;
using Afro.API.src.Infrastructure.Persistence;
using Afro.API.src.Modules.Listings.Constants;
using Afro.API.src.Modules.Listings.Domain;
using Microsoft.EntityFrameworkCore;

namespace Afro.API.src.Modules.Listings.Properties.UpdateProperty;

public sealed class UpdatePropertyHandler(AppDbContext dbContext)
{
    public async Task<Result<PropertyResponse>> HandleAsync(Guid propertyId, UpdatePropertyCommand command, CancellationToken ct)
    {
        var property = await dbContext.Properties
            .Include(p => p.PropertyPurpose)
            .Include(p => p.PropertyType)
            .FirstOrDefaultAsync(x => x.Id == propertyId, ct);

        if (property is null)
        {
            return Result<PropertyResponse>.Failure(ListingErrors.PropertyNotFound);
        }

        if (property.Status == ListingStatus.Archived)
        {
            return Result<PropertyResponse>.Failure(ListingErrors.ArchivedPropertyCannotBeUpdated);
        }

        var ownerExists = await dbContext.Owners.AnyAsync(x => x.Id == command.OwnerId && !x.IsArchived, ct);

        if (!ownerExists)
        {
            return Result<PropertyResponse>.Failure(ListingErrors.OwnerNotFound);
        }

        var propertyPurpose = await dbContext.Set<PropertyPurpose>()
                .FirstOrDefaultAsync(x => x.Id == command.PropertyPurposeId && x.IsActive, ct);

        if (propertyPurpose is null || !propertyPurpose.IsActive)
        {
            return Result<PropertyResponse>.Failure(ListingErrors.PropertyPurposeNotFound);
        }

        var propertyType = await dbContext.Set<Domain.PropertyType>()
                .FirstOrDefaultAsync(x => x.Id == command.PropertyTypeId && x.IsActive, ct);

        if (propertyType is null || !propertyType.IsActive)
        {
            return Result<PropertyResponse>.Failure(ListingErrors.PropertyTypeNotFound);
        }

        // Update property
        property.Update(
            command.OwnerId,
            command.Title,
            command.Description,
            command.Price,
            propertyPurpose,
            propertyType,
            command.Bedrooms,
            command.Bathrooms,
            command.Area,
            command.Country,
            command.City,
            command.AddressLine

        );

        await dbContext.SaveChangesAsync(ct);

        var response = new PropertyResponse(
                property.Id,
                property.OwnerId,
                property.Title,
                property.Description,
                property.Price,
                new PropertyConfigurationResponse(
                    propertyPurpose.Id,
                    propertyPurpose.Code,
                    propertyPurpose.Name
                ),
                new PropertyConfigurationResponse(
                    propertyType.Id,
                    propertyType.Code,
                    propertyType.Name
                ),
                property.Status,
                property.Country,
                property.City
        );

        return Result<PropertyResponse>.Success(response);


    }
}
