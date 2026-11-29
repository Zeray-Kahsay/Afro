using Afro.API.src.BuildingBlocks.Results;
using Afro.API.src.Infrastructure.Persistence;
using Afro.API.src.Modules.Listings.Constants;
using Afro.API.src.Modules.Listings.Properties.PropertyType.Commands;
using Afro.API.src.Modules.Listings.Properties.PropertyType.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Afro.API.src.Modules.Listings.Properties.PropertyType.Handlers;

public sealed class CreatePropertyTypeHandler(AppDbContext dbContext)
{
    public async Task<Result<PropertyTypeResponse>> HandleAsync(CreatePropertyTypeCommand command, CancellationToken ct)
    {
        var normalizeCode = command.Code.NormalizeCode();

        var codeExists = await dbContext.PropertyTypes.AnyAsync(x => x.Code == normalizeCode, ct);

        if (codeExists)
        {
            return Result<PropertyTypeResponse>.Failure(ListingErrors.PropertyTypeCodeAlreadyExists);
        }

        var propertyType = Domain.PropertyType.Create(
            command.Code,
            command.Name,
            command.Description,
            command.DisplayOrder

        );

        await dbContext.PropertyTypes.AddAsync(propertyType, ct);

        await dbContext.SaveChangesAsync(ct);

        var response = MapToResponse(propertyType);

        return Result<PropertyTypeResponse>.Success(response);
    }

    private static PropertyTypeResponse MapToResponse(Domain.PropertyType propertyType)
    {
        return new PropertyTypeResponse(
            propertyType.Id,
            propertyType.Code,
            propertyType.Name,
            propertyType.Description,
            propertyType.IsActive,
            propertyType.DisplayOrder,
            propertyType.CreatedAtUtc,
            propertyType.UpdatedAtUtc
        );
    }
}
