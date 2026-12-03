using Afro.API.src.BuildingBlocks.Results;
using Afro.API.src.Modules.Identity.Constants;
using Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Commands;
using Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Handlers;
using Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Queries;
using Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Afro.API.src.Modules.Listings.Properties.PropertyPurposes.Endpoints;

public static class PropertyPurposeEndpoints
{
    public static RouteGroupBuilder MapPropertyPurposeEndpoints(
     this RouteGroupBuilder group)
    {
        var adminGroup = group.MapGroup("/admin/property-purposes")
            .WithTags("Admin - Property Purposes")
            .RequireAuthorization(policy =>
                policy.RequireRole(RoleNames.Admin));

        // Admin Endpoints
        adminGroup.MapCreatePropertyPurpose();
        adminGroup.MapUpdatePropertyPurpose();
        adminGroup.MapGetPropertyPurpose();
        adminGroup.MapSearchPropertyPurposes();
        adminGroup.MapActivatePropertyPurpose();
        adminGroup.MapDeactivatePropertyPurpose();

        // Public Endpoints
        group.MapGetActivePropertyPurposes();

        return group;
    }

    private static RouteGroupBuilder MapCreatePropertyPurpose(
        this RouteGroupBuilder group)
    {
        group.MapPost(
            "/",
            async (
                CreatePropertyPurposeCommand command,
                [FromServices] CreatePropertyPurposeValidator validator,
                [FromServices] CreatePropertyPurposeHandler handler,
                CancellationToken ct) =>
            {
                await validator.ValidateAndThrowAsync(command, ct);

                var result = await handler.HandleAsync(command, ct);

                return result.ToApiResult();
            })
            .WithName("CreatePropertyPurpose")
            .WithSummary("Create a property purpose");

        return group;
    }

    private static RouteGroupBuilder MapUpdatePropertyPurpose(
        this RouteGroupBuilder group)
    {
        group.MapPut(
            "/{id:guid}",
            async (
                Guid id,
                UpdatePropertyPurposeCommand command,
                [FromServices] UpdatePropertyPurposeValidator validator,
                [FromServices] UpdatePropertyPurposeHandler handler,
                CancellationToken ct) =>
            {
                await validator.ValidateAndThrowAsync(command, ct);

                var result = await handler.HandleAsync(id, command, ct);

                return result.ToApiResult();
            })
            .WithName("UpdatePropertyPurpose")
            .WithSummary("Update a property purpose");

        return group;
    }

    private static RouteGroupBuilder MapGetPropertyPurpose(
        this RouteGroupBuilder group)
    {
        group.MapGet(
            "/{id:guid}",
            async (
                Guid id,
                [FromServices] GetPropertyPurposeHandler handler,
                CancellationToken ct) =>
            {
                var query = new GetPropertyPurposeQuery(id);

                var result = await handler.HandleAsync(query, ct);

                return result.ToApiResult();
            })
            .WithName("GetPropertyPurpose")
            .WithSummary("Get a property purpose by ID");

        return group;
    }

    private static RouteGroupBuilder MapSearchPropertyPurposes(
        this RouteGroupBuilder group)
    {
        group.MapGet(
            "/",
            async (
                [AsParameters] SearchPropertyPurposeQuery query,
                [FromServices] SearchPropertyPurposeHandler handler,
                CancellationToken ct) =>
            {
                var result = await handler.HandleAsync(query, ct);

                return result.ToApiResult();
            })
            .WithName("SearchPropertyPurposes")
            .WithSummary("Search property purposes");

        return group;
    }

    private static RouteGroupBuilder MapActivatePropertyPurpose(
        this RouteGroupBuilder group)
    {
        group.MapPatch(
            "/{id:guid}/activate",
            async (
                Guid id,
                [FromServices] ActivatePropertyPurposeHandler handler,
                CancellationToken ct) =>
            {
                var command = new ActivatePropertyPurposeCommand(id);

                var result = await handler.HandleAsync(command, ct);

                return result.ToApiResult();
            })
            .WithName("ActivatePropertyPurpose")
            .WithSummary("Activate a property purpose");

        return group;
    }

    private static RouteGroupBuilder MapDeactivatePropertyPurpose(
        this RouteGroupBuilder group)
    {
        group.MapPatch(
            "/{id:guid}/deactivate",
            async (
                Guid id,
                [FromServices] DeactivatePropertyPurposeHandler handler,
                CancellationToken ct) =>
            {
                var command = new DeactivatePropertyPurposeCommand(id);

                var result = await handler.HandleAsync(command, ct);

                return result.ToApiResult();
            })
            .WithName("DeactivatePropertyPurpose")
            .WithSummary("Deactivate a property purpose");

        return group;
    }

    private static RouteGroupBuilder MapGetActivePropertyPurposes(
        this RouteGroupBuilder group)
    {
        group.MapGet(
            "/property-purposes/active",
            async (
                [FromServices] GetActivePropertyPurposeHandler handler,
                CancellationToken ct) =>
            {
                var result = await handler.HandleAsync(ct);

                return result.ToApiResult();
            })
            .AllowAnonymous()
            .WithName("GetActivePropertyPurposes")
            .WithSummary("Get active property purposes");

        return group;
    }
}
