using Afro.API.src.BuildingBlocks.Results;
using Afro.API.src.Infrastructure.Persistence;
using Afro.API.src.Modules.Listings.Properties.PropertyType.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Afro.API.src.Modules.Listings.Properties.PropertyType.Handlers;

public sealed class GetActivePropertyTypesHandler(AppDbContext dbContext)
{
    public async Task<Result<IReadOnlyCollection<PropertyTypeOptionResponse>>> HandleAsync(CancellationToken ct)
    {
        var propertyTypes = await dbContext.PropertyTypes
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Name)
                .Select(x => new PropertyTypeOptionResponse(
                    x.Id,
                    x.Code,
                    x.Name,
                    x.DisplayOrder
                )).ToListAsync(ct);
        
        return Result<IReadOnlyCollection<PropertyTypeOptionResponse>>.Success(propertyTypes);
    }
}
