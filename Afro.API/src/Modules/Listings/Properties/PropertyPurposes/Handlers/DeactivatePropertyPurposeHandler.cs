using Afro.API.Modules.BuildingBlocks.Results;
using Afro.API.src.Infrastructure.Persistence;
using Afro.API.src.Modules.Listings.Constants;
using Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Commands;
using Microsoft.EntityFrameworkCore;

namespace Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Handlers;

public sealed class DeactivatePropertyPurposeHandler(AppDbContext dbContext)
{
    public async Task<Result> HandleAsync(
    DeactivatePropertyPurposeCommand command,
    CancellationToken ct)
    {
        var propertyPurpose = await dbContext.PropertyPurposes
            .FirstOrDefaultAsync(x => x.Id == command.Id, ct);

        if (propertyPurpose is null)
        {
            return Result.Failure(
                ListingErrors.PropertyPurposeNotFound);
        }

        if (!propertyPurpose.IsActive)
        {
            return Result.Failure(
                ListingErrors.PropertyPurposeAlreadyInactive);
        }

        propertyPurpose.Deactivate();

        await dbContext.SaveChangesAsync(ct);

        return Result.Success();
    }

}
