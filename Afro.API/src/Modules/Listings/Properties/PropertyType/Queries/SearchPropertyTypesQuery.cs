namespace Afro.API.src.Modules.Listings.Properties.PropertyType.Queries;

    public sealed record SearchPropertyTypesQuery(
        string? Search,
        bool? IsActive // IsActive = null means retrieve both active and inactive records
    );


