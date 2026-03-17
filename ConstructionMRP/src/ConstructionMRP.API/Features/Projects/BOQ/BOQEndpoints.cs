using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ConstructionMRP.API.Features.Projects.BOQ;

public static class BOQEndpoints
{
    public static void MapBOQEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/projects/{projectId:guid}/boq")
            .RequireAuthorization("Authenticated")
            .WithTags("Projects BOQ");

        group.MapGet("/", async (Guid projectId, IMediator mediator) =>
        {
            var result = await mediator.Send(new GetProjectBOQQuery(projectId));
            return Results.Ok(new { data = result });
        })
        .WithName("GetProjectBOQ")
        .Produces<object>(StatusCodes.Status200OK);

        group.MapPost("/lock", async (Guid projectId, IMediator mediator) =>
        {
            var result = await mediator.Send(new LockBOQCommand(projectId));
            if (!result) return Results.BadRequest(new { message = "Project not found or already locked" });
            return Results.Ok(new { message = "BOQ Locked Successfully" });
        })
        .RequireAuthorization("AdminOrPM")
        .WithName("LockProjectBOQ")
        .Produces<object>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapPost("/import", async (Guid projectId, IFormFile file, ClaimsPrincipal user, IMediator mediator) =>
        {
            if (file == null || file.Length == 0) return Results.BadRequest(new { message = "Empty file" });

            var userIdString = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdString, out Guid userId)) return Results.Unauthorized();

            var result = await mediator.Send(new ImportBOQCommand(projectId, file, userId));
            
            if (!result) return Results.BadRequest(new { message = "Failed to import BOQ. Project may be locked or not found." });
            return Results.Ok(new { message = "BOQ imported successfully" });
        })
        .RequireAuthorization("FieldAccess")
        .DisableAntiforgery() // Needed for IFormFile POST in Minimal APIs inside some versions
        .WithName("ImportProjectBOQ")
        .Produces<object>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);
    }
}
