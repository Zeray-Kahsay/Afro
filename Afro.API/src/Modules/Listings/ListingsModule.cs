using Afro.API.src.Modules.Listings.Owners.ArchiveOwner;
using Afro.API.src.Modules.Listings.Owners.ClearOwner;
using Afro.API.src.Modules.Listings.Owners.CreateOwner;
using Afro.API.src.Modules.Listings.Owners.GetOwner;
using Afro.API.src.Modules.Listings.Owners.RestoreOwner;
using Afro.API.src.Modules.Listings.Owners.SearchOwners;
using Afro.API.src.Modules.Listings.Owners.UpdateOwner;
using Afro.API.src.Modules.Listings.Properties.ArchiveProperty;
using Afro.API.src.Modules.Listings.Properties.CreateProperty;
using Afro.API.src.Modules.Listings.Properties.GetProperty;
using Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Handlers;
using Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Validators;
using Afro.API.src.Modules.Listings.Properties.PropertyType.Handlers;
using Afro.API.src.Modules.Listings.Properties.PropertyType.Validators;
using Afro.API.src.Modules.Listings.Properties.PublishProperty;
using Afro.API.src.Modules.Listings.Properties.SearchProperties;
using Afro.API.src.Modules.Listings.Properties.SetPropertyCoverImage;
using Afro.API.src.Modules.Listings.Properties.UpdateProperty;
using Afro.API.src.Modules.Listings.Properties.UploadPropertyImages;

namespace Afro.API.src.Modules.Listings;

public static class ListingsModule
{
    public static IServiceCollection AddListingsModule(this IServiceCollection services)
    {
        services.AddScoped<CreateOwnerHandler>();
        services.AddScoped<CreateOwnerValidator>();

        services.AddScoped<GetOwnerHandler>();

        services.AddScoped<UpdateOwnerHandler>();
        services.AddScoped<UpdateOwnerValidator>();

        services.AddScoped<SearchOwnerHandler>();

        services.AddScoped<ArchiveOwnerHandler>();
        services.AddScoped<ArchiveOwnerValidator>();

        services.AddScoped<CreatePropertyHandler>();
        services.AddScoped<CreatePropertyValidator>();

        services.AddScoped<UploadPropertyImagesValidator>();

        services.AddScoped<SetPropertyCoverImageHandler>();

        services.AddScoped<GetPropertyHandler>();

        services.AddScoped<PublishPropertyHandler>();

        services.AddScoped<SearchPropertiesHandler>();
        services.AddScoped<SearchPropertiesValidator>();
        services.AddScoped<ArchivePropertyHandler>();

        services.AddScoped<UpdatePropertyHandler>();
        services.AddScoped<UpdatePropertyValidator>();

        services.AddScoped<RestoreOwnerHandler>();

        services.AddScoped<ClearOwnerHandler>();

        services.AddScoped<UploadPropertyImagesHandler>();

        services.AddScoped<CreatePropertyTypeHandler>();
        services.AddScoped<CreatePropertyTypeValidator>();

        services.AddScoped<UpdatePropertyTypeHandler>();
        services.AddScoped<UpdatePropertyTypeValidator>();

        services.AddScoped<GetPropertyTypeHandler>();

        services.AddScoped<SearchPropertyTypesHandler>();

        services.AddScoped<ActivatePropertyTypeHandler>();

        services.AddScoped<DeactivatePropertyTypeHandler>();

        services.AddScoped<GetActivePropertyTypesHandler>();

        services.AddScoped<CreatePropertyPurposeHandler>();
        services.AddScoped<CreatePropertyPurposeValidator>();

        services.AddScoped<UpdatePropertyPurposeHandler>();
        services.AddScoped<UpdatePropertyPurposeValidator>();

        services.AddScoped<ActivatePropertyPurposeHandler>();

        services.AddScoped<DeactivatePropertyTypeHandler>();

        services.AddScoped<GetActivePropertyPurposeHandler>();

        services.AddScoped<GetPropertyPurposeHandler>();

        services.AddScoped<SearchPropertyPurposeHandler>();






        return services;
    }
}
