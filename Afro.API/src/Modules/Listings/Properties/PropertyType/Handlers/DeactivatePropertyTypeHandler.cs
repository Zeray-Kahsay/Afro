using Afro.API.Modules.BuildingBlocks.Results;
using Afro.API.src.Infrastructure.Persistence;
using Afro.API.src.Modules.Listings.Constants;
using Afro.API.src.Modules.Listings.Properties.PropertyType.Commands;
using Microsoft.EntityFrameworkCore;

namespace Afro.API.src.Modules.Listings.Properties.PropertyType.Handlers;

public sealed class DeactivatePropertyTypeHandler(AppDbContext dbContext)
{
    public async Task<Result> HandleAsync(DeactivatePropertyTypeCommand command, CancellationToken ct)
    {
        var propertyType = await dbContext.PropertyTypes
                .FirstOrDefaultAsync(x => x.Id == command.Id, ct);
        
        if (propertyType is null)
        {
            return Result.Failure(ListingErrors.PropertyTypeNotFound);
        }

        if (!propertyType.IsActive)
        {
            return Result.Failure(ListingErrors.PropertyTypeAlreadyInactive);
        }

        propertyType.Deactivate();

        await dbContext.SaveChangesAsync(ct);

        return Result.Success();
    }
}
