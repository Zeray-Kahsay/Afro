
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using Afro.API.src.BuildingBlocks.Results;
using Afro.API.src.Modules.Identity.Constants;
using Afro.API.src.Modules.Listings.Properties.PropertyType.Commands;
using Afro.API.src.Modules.Listings.Properties.PropertyType.Validators;
using Afro.API.src.Modules.Listings.Properties.PropertyType.Handlers;
using Afro.API.src.Modules.Listings.Properties.PropertyType.Queries;


namespace Afro.API.src.Modules.Listings.Properties.PropertyType.Endpoints;

public static class PropertyTypeEndpoints
{
    public static RouteGroupBuilder MapPropertyTypeEndpoints(
        this RouteGroupBuilder group)
    {
        var adminGroup = group.MapGroup("/admin/property-types")
            .WithTags("Admin - Property Types")
            .RequireAuthorization(policy =>
               policy.RequireRole(RoleNames.Admin));

        // Admin Endpoints
        adminGroup.MapCreatePropertyType();
        adminGroup.MapUpdatePropertyType();
        adminGroup.MapGetPropertyType();
        adminGroup.MapSearchPropertyTypes();
        adminGroup.MapActivatePropertyType();
        adminGroup.MapDeactivatePropertyType();

        // Public Endpoints
        group.MapGetActivePropertyTypes();

        return group;
    }

    private static RouteGroupBuilder MapGetActivePropertyTypes(this RouteGroupBuilder group)
    {
        group.MapGet(
            "/property-types/active",
            async (
                [FromServices] GetActivePropertyTypesHandler handler,
                CancellationToken ct) =>
            {
                var result = await handler.HandleAsync(ct);

                return result.ToApiResult();
            }
        ).AllowAnonymous()
        .WithName("GetActivePropertyTypes")
        .WithSummary("Get active property types");

        return group;
    }

    private static RouteGroupBuilder MapCreatePropertyType(
        this RouteGroupBuilder group)
    {
        group.MapPost(
            "/",
        async (
                CreatePropertyTypeCommand command,
                [FromServices] CreatePropertyTypeValidator validator,
                [FromServices] CreatePropertyTypeHandler handler,
                CancellationToken ct) =>
            {
                await validator.ValidateAndThrowAsync(command, ct);

                var result = await handler.HandleAsync(command, ct);

                return result.ToApiResult();
            })
            .WithName("CreatePropertyType")
            .WithSummary("Create a property type");

        return group;
    }

    private static RouteGroupBuilder MapUpdatePropertyType(
        this RouteGroupBuilder group)
    {
        group.MapPut(
            "/{id:guid}",
        async (
                Guid id,
                UpdatePropertyTypeCommand command,
                [FromServices] UpdatePropertyTypeValidator validator,
                [FromServices] UpdatePropertyTypeHandler handler,
                CancellationToken ct) =>
            {
                await validator.ValidateAndThrowAsync(command, ct);

                var result = await handler.HandleAsync(id, command, ct);

                return result.ToApiResult();
            })
            .WithName("UpdatePropertyType")
            .WithSummary("Update a property type");

        return group;
    }

    private static RouteGroupBuilder MapGetPropertyType(
        this RouteGroupBuilder group)
    {
        group.MapGet(
            "/{id:guid}",
        async (
                Guid id,
                [FromServices] GetPropertyTypeHandler handler,
                CancellationToken ct) =>
            {
                var query = new GetPropertyTypeQuery(id);

                var result = await handler.HandleAsync(query, ct);

                return result.ToApiResult();
            })
            .WithName("GetPropertyType")
            .WithSummary("Get a property type by ID");

        return group;
    }

    private static RouteGroupBuilder MapSearchPropertyTypes(
        this RouteGroupBuilder group)
    {
        group.MapGet(
            "/",
        async (
                [AsParameters] SearchPropertyTypesQuery query,
                [FromServices] SearchPropertyTypesHandler handler,
                CancellationToken ct) =>
            {
                var result = await handler.HandleAsync(query, ct);

                return result.ToApiResult();
            })
            .WithName("SearchPropertyTypes")
            .WithSummary("Search property types");

        return group;
    }

    private static RouteGroupBuilder MapActivatePropertyType(
        this RouteGroupBuilder group)
    {
        group.MapPatch(
            "/{id:guid}/activate",
        async (
                Guid id,
                [FromServices] ActivatePropertyTypeHandler handler,
                CancellationToken ct) =>
            {
                var command = new ActivatePropertyTypeCommand(id);

                var result = await handler.HandleAsync(command, ct);

                return result.ToApiResult();
            })
            .WithName("ActivatePropertyType")
            .WithSummary("Activate a property type");

        return group;
    }

    private static RouteGroupBuilder MapDeactivatePropertyType(
        this RouteGroupBuilder group)
    {
        group.MapPatch(
            "/{id:guid}/deactivate",
        async (
                Guid id,
                [FromServices] DeactivatePropertyTypeHandler handler,
                CancellationToken ct) =>
            {
                var command = new DeactivatePropertyTypeCommand(id);

                var result = await handler.HandleAsync(command, ct);

                return result.ToApiResult();
            })
            .WithName("DeactivatePropertyType")
            .WithSummary("Deactivate a property type");

        return group;
    }
}
