using Afro.API.src.BuildingBlocks.Results;
using Afro.API.src.Infrastructure.Persistence;
using Afro.API.src.Modules.Listings.Constants;
using Afro.API.src.Modules.Listings.Properties.PropertyType.Commands;
using Afro.API.src.Modules.Listings.Properties.PropertyType.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Afro.API.src.Modules.Listings.Properties.PropertyType.Handlers;

public sealed class UpdatePropertyTypeHandler(AppDbContext dbContext)
{
    public async Task<Result<PropertyTypeResponse>> HandleAsync(
       Guid id,
       UpdatePropertyTypeCommand command,
       CancellationToken ct)
    {
        var propertyType = await dbContext.PropertyTypes
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (propertyType is null)
        {
            return Result<PropertyTypeResponse>.Failure(
                ListingErrors.PropertyTypeNotFound
            );
        }

        propertyType.Update(
            command.Name,
            command.Description,
            command.DisplayOrder
        );

        await dbContext.SaveChangesAsync(ct);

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
