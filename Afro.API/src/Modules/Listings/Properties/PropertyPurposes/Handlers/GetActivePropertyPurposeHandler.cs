using Afro.API.src.BuildingBlocks.Results;
using Afro.API.src.Infrastructure.Persistence;
using Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Handlers;

public sealed class GetActivePropertyPurposeHandler(AppDbContext dbContext)
{
    public async Task<Result<IReadOnlyCollection<PropertyPurposeOptionResponse>>>
       HandleAsync(CancellationToken ct)
    {
        var propertyPurposes = await dbContext.PropertyPurposes
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Name)
            .Select(x => new PropertyPurposeOptionResponse(
                x.Id,
                x.Code,
                x.Name,
                x.DisplayOrder))
            .ToListAsync(ct);

        return Result<IReadOnlyCollection<PropertyPurposeOptionResponse>>
            .Success(propertyPurposes);
    }
}
