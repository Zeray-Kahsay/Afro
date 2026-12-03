using Afro.API.src.BuildingBlocks.Results;
using Afro.API.src.Infrastructure.Persistence;
using Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Contracts;
using Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Queries;
using Microsoft.EntityFrameworkCore;

namespace Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Handlers;

public sealed class SearchPropertyPurposeHandler(AppDbContext dbContext)
{
    public async Task<Result<IReadOnlyCollection<PropertyPurposeResponse>>>
       HandleAsync(
           SearchPropertyPurposeQuery query,
           CancellationToken ct)
    {
        var propertyPurposes = dbContext.PropertyPurposes
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();

            propertyPurposes = propertyPurposes.Where(x =>
                x.Name.Contains(search) ||
                x.Code.Contains(search));
        }

        if (query.IsActive.HasValue)
        {
            propertyPurposes = propertyPurposes.Where(
                x => x.IsActive == query.IsActive.Value);
        }

        var results = await propertyPurposes
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Name)
            .Select(x => new PropertyPurposeResponse(
                x.Id,
                x.Code,
                x.Name,
                x.Description,
                x.IsActive,
                x.DisplayOrder,
                x.CreatedAtUtc,
                x.UpdatedAtUtc))
            .ToListAsync(ct);

        return Result<IReadOnlyCollection<PropertyPurposeResponse>>
            .Success(results);
    }
}
