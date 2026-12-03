using Afro.API.src.BuildingBlocks.Results;
using Afro.API.src.Infrastructure.Persistence;
using Afro.API.src.Modules.Listings.Constants;
using Afro.API.src.Modules.Listings.Domain;
using Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Commands;
using Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Handlers;

public sealed class CreatePropertyPurposeHandler(AppDbContext dbContext)
{
    public async Task<Result<PropertyPurposeResponse>> HandleAsync(CreatePropertyPurposeCommand command, CancellationToken ct)
    {
        var normalizeCode = command.Code.NormalizeCode();

        var codeExists = await dbContext.PropertyPurposes
                .AnyAsync(x => x.Code == normalizeCode, ct);

        if (codeExists)
        {
            return Result<PropertyPurposeResponse>.Failure(ListingErrors.PropertyPurposeCodeAlreadyExists);
        }

        var propertyPurpose = PropertyPurpose.Create(
            command.Code,
            command.Name,
            command.Description,
            command.DisplayOrder
        );

        await dbContext.PropertyPurposes.AddAsync(propertyPurpose, ct);

        await dbContext.SaveChangesAsync(ct);

        var response = MapToResponse(propertyPurpose);

        return Result<PropertyPurposeResponse>.Success(response);
    }

    private static PropertyPurposeResponse MapToResponse(
      PropertyPurpose propertyPurpose)
    {
        return new PropertyPurposeResponse(
            propertyPurpose.Id,
            propertyPurpose.Code,
            propertyPurpose.Name,
            propertyPurpose.Description,
            propertyPurpose.IsActive,
            propertyPurpose.DisplayOrder,
            propertyPurpose.CreatedAtUtc,
            propertyPurpose.UpdatedAtUtc);
    }
}
