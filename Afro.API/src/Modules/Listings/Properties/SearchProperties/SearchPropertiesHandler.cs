using Afro.API.src.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Afro.API.src.Modules.Listings.Properties.SearchProperties;

public sealed class SearchPropertiesHandler(AppDbContext dbContext)
{
    public async Task<SearchPropertiesResponse> HandleAsync(SearchPropertiesQuery query, CancellationToken ct)
    {
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var properties = dbContext.Properties
                    .AsNoTracking()
                    .AsQueryable();

        // Search by TITLE || DESCRIPTION
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();

            properties = properties.Where(x =>
                x.Title.Contains(search) ||
                x.Description.Contains(search)
            );
        }

        // Search by OWNER
        if (!string.IsNullOrWhiteSpace(query.OwnerPhoneNumber))
        {
            properties = properties.Where(x => x.Owner.PhoneNumber == query.OwnerPhoneNumber);
        }

        //Search by PURPOSE
        if (query.PropertyPurposeId.HasValue)
        {
            properties = properties.Where(x => x.PropertyPurposeId == query.PropertyPurposeId.Value);
        }

        // Search by TYPE
        if (query.PropertyTypeId.HasValue)
        {
            properties = properties.Where(x => x.PropertyTypeId == query.PropertyTypeId.Value);
        }

        // Search by STATUS
        if (query.Status.HasValue)
        {
            properties = properties.Where(x => x.Status == query.Status.Value);
        }

        // Country
        if (!string.IsNullOrWhiteSpace(query.Country))
        {
            var country = query.Country.Trim();
            properties = properties.Where(x => x.Country == country);
        }

        // City
        if (!string.IsNullOrWhiteSpace(query.City))
        {
            var city = query.City.Trim();
            properties = properties.Where(x => x.City == city);
        }

        // Price

        if (query.MinPrice.HasValue)
        {
            properties = properties.Where(x => x.Price >= query.MinPrice.Value);
        }

        if (query.MaxPrice.HasValue)
        {
            properties = properties.Where(x => x.Price <= query.MaxPrice.Value);
        }

        // KEYSET PAGINATION
        if (query.CursorCreateAtUtc.HasValue && query.CursorId.HasValue)
        {
            var cursorDate = query.CursorCreateAtUtc.Value;
            var cursorId = query.CursorId.Value;

            properties = properties.Where(x => x.CreatedAtUtc < cursorDate ||
            (
                x.CreatedAtUtc == cursorDate && x.Id.CompareTo(cursorId) < 0
            ));
        }

        // FETCH
        var results = await properties
                .OrderByDescending(x => x.CreatedAtUtc)
                .ThenByDescending(x => x.Id)
                .Take(pageSize + 1)
                .Select(x => new PropertySummaryResponse(
                    x.Id,
                    x.Title,
                    x.Price,
                    x.City,
                    x.Owner.FullName,
                    x.Owner.PhoneNumber,
                    new PropertyConfigurationResponse(
                        x.PropertyPurpose.Id,
                        x.PropertyPurpose.Code,
                        x.PropertyPurpose.Name
                    ),
                    new PropertyConfigurationResponse(
                        x.PropertyType.Id,
                        x.PropertyType.Code,
                        x.PropertyType.Name
                    ),
                    x.Status,
                    x.Images
                        .Where(i => i.IsCover)
                        .Select(i => i.Url)
                        .FirstOrDefault(),
                    x.CreatedAtUtc
                )).ToListAsync(ct);


        // CURSOR CALCULATION
        var hasNext = results.Count > pageSize;

        if (hasNext)
        {
            results.RemoveAt(results.Count - 1);
        }

        var last = results.LastOrDefault();

        return new SearchPropertiesResponse(
            results,
            hasNext ? last?.CreatedAtUtc : null,
            hasNext ? last?.Id : null
        );

    }

}
