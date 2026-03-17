using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ConstructionMRP.API.Features.Projects;

public static class ProjectEndpoints
{
    public static void MapProjectEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/projects")
            .RequireAuthorization("Authenticated")
            .WithTags("Projects");

        group.MapGet("/", async (IMediator mediator) =>
        {
            var result = await mediator.Send(new GetProjectsQuery());
            return Results.Ok(new { data = result });
        })
        .WithName("GetProjects")
        .Produces<object>(StatusCodes.Status200OK);


        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            var result = await mediator.Send(new GetProjectByIdQuery(id));
            if (result == null) return Results.NotFound(new { message = "Project not found" });
            return Results.Ok(new { data = result });
        })
        .WithName("GetProjectById")
        .Produces<object>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        // ---- STOCK ENDPOINTS ----
        var stockGroup = app.MapGroup("/api/v1/projects/{projectId:guid}/stock")
            .RequireAuthorization("Authenticated")
            .WithTags("Projects", "Stock");

        stockGroup.MapGet("/", async (Guid projectId, IMediator mediator) =>
        {
            var result = await mediator.Send(new Stock.GetProjectStockQuery(projectId));
            return Results.Ok(new { data = result });
        });

        stockGroup.MapPost("/", async (Guid projectId, [FromBody] Stock.UpsertProjectStockCommand command, IMediator mediator) =>
        {
            if (projectId != command.ProjectId) return Results.BadRequest("Project ID mismatch");
            var result = await mediator.Send(command);
            return Results.Ok(new { data = result });
        })
        .RequireAuthorization("AdminOrPM");

        group.MapPost("/", async ([FromBody] CreateProjectRequest request, IMediator mediator) =>
        {
            var result = await mediator.Send(new CreateProjectCommand(request));
            return Results.Created($"/api/v1/projects/{result.Id}", new { data = result });
        })
        .RequireAuthorization("AdminOrPM") // Only Admin or ProjectManager can create
        .WithName("CreateProject")
        .Produces<object>(StatusCodes.Status201Created)
        .ProducesValidationProblem();

        group.MapPut("/{id:guid}", async (Guid id, [FromBody] UpdateProjectRequest request, IMediator mediator) =>
        {
            var result = await mediator.Send(new UpdateProjectCommand(id, request));
            if (result == null) return Results.NotFound(new { message = "Project not found" });
            return Results.Ok(new { data = result });
        })
        .RequireAuthorization("AdminOrPM") // Only Admin or ProjectManager can update
        .WithName("UpdateProject")
        .Produces<object>(StatusCodes.Status200OK)
        .ProducesValidationProblem()
        .Produces(StatusCodes.Status404NotFound);
    }
}
