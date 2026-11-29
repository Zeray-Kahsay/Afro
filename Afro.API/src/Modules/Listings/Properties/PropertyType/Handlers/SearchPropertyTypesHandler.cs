using Afro.API.src.BuildingBlocks.Results;
using Afro.API.src.Infrastructure.Persistence;
using Afro.API.src.Modules.Listings.Properties.PropertyType.Contracts;
using Afro.API.src.Modules.Listings.Properties.PropertyType.Queries;
using Microsoft.EntityFrameworkCore;

namespace Afro.API.src.Modules.Listings.Properties.PropertyType.Handlers;

public sealed class SearchPropertyTypesHandler(AppDbContext dbContext)
{
    public async Task<Result<IReadOnlyCollection<PropertyTypeResponse>>> HandleAsync(
    SearchPropertyTypesQuery query,
    CancellationToken ct)
    {
        var propertyTypes = dbContext.PropertyTypes
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();

            propertyTypes = propertyTypes.Where(x =>
                x.Name.Contains(search) ||
                x.Code.Contains(search)
            );
        }

        if (query.IsActive.HasValue)
        {
            propertyTypes = propertyTypes.Where(
                x => x.IsActive == query.IsActive.Value
            );
        }

        var results = await propertyTypes
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Name)
            .Select(x => new PropertyTypeResponse(
                x.Id,
                x.Code,
                x.Name,
                x.Description,
                x.IsActive,
                x.DisplayOrder,
                x.CreatedAtUtc,
                x.UpdatedAtUtc
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyCollection<PropertyTypeResponse>>.Success(results);
    }

}
