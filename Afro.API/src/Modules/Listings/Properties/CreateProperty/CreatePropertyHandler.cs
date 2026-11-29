using Afro.API.src.BuildingBlocks.Results;
using Afro.API.src.Infrastructure.Persistence;
using Afro.API.src.Modules.Listings.Constants;
using Afro.API.src.Modules.Listings.Domain;
using Microsoft.EntityFrameworkCore;

namespace Afro.API.src.Modules.Listings.Properties.CreateProperty;

public sealed class CreatePropertyHandler(AppDbContext dbContext)
{
    public async Task<Result<PropertyResponse>> HandleAsync(
        CreatePropertyCommand command, CancellationToken ct)
    {

        var ownerExists = await dbContext.Owners.AnyAsync(
            x => x.Id == command.OwnerId && !x.IsArchived, ct
        );

        if (!ownerExists)
        {
            return Result<PropertyResponse>.Failure(ListingErrors.OwnerNotFound);
        }

        var purpose = await dbContext.Set<PropertyPurpose>()
              .FirstOrDefaultAsync(x => x.Id == command.PropertyPurposeId && x.IsActive, ct);

        if (purpose is null || !purpose.IsActive)
        {
            return Result<PropertyResponse>.Failure(ListingErrors.PropertyPurposeNotFound);
        }

        var type = await dbContext.Set<Domain.PropertyType>()
                .FirstOrDefaultAsync(x => x.Id == command.PropertyTypeId && x.IsActive, ct);

        if (type is null || !type.IsActive)
        {
            return Result<PropertyResponse>.Failure(ListingErrors.PropertyTypeNotFound);
        }

        var property = Property.Create(
                command.OwnerId,
                command.Title,
                command.Description,
                command.Price,
                purpose,
                type,
                command.Bedrooms,
                command.Bathrooms,
                command.Area,
                command.Country,
                command.City,
                command.AddressLine);

        dbContext.Properties.Add(property);

        await dbContext.SaveChangesAsync(ct);


        var response = new PropertyResponse(
                    property.Id,
                    property.OwnerId,
                    property.Title,
                    property.Description,
                    property.Price,
                    new PropertyConfigurationResponse(
                        purpose.Id,
                        purpose.Code,
                        purpose.Name
                    ),
                    new PropertyConfigurationResponse(
                        type.Id,
                        type.Code,
                        type.Name
                    ),
                    property.Status,
                    property.Country,
                    property.City
        );

        return Result<PropertyResponse>.Success(response);
    }
}
