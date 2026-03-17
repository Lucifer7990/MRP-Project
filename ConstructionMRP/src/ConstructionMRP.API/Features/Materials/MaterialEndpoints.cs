using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ConstructionMRP.API.Features.Materials;

public static class MaterialEndpoints
{
    public static void MapMaterialEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/materials")
            .WithTags("Materials")
            .RequireAuthorization();

        group.MapGet("/", async ([FromQuery] string? searchTerm, [FromQuery] int page, [FromQuery] int pageSize, IMediator mediator) =>
        {
            var query = new GetMaterialsQuery(searchTerm, page == 0 ? 1 : page, pageSize == 0 ? 20 : pageSize);
            var result = await mediator.Send(query);
            return Results.Ok(new { data = result });
        });

        group.MapPost("/", async ([FromBody] CreateMaterialCommand command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return Results.Created($"/api/v1/materials/{result.Id}", new { data = result });
        });

        group.MapPut("/{id:guid}", async (Guid id, [FromBody] UpdateMaterialCommand command, IMediator mediator) =>
        {
            if (id != command.Id) return Results.BadRequest("ID mismatch");
            var result = await mediator.Send(command);
            return Results.Ok(new { data = result });
        });

        group.MapDelete("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            await mediator.Send(new DeleteMaterialCommand(id));
            return Results.NoContent();
        })
        .RequireAuthorization("AdminOrPM");

        group.MapPost("/import", async (IFormFile file, IMediator mediator) =>
        {
            var success = await mediator.Send(new ImportMaterialsCommand(file));
            if (!success) return Results.BadRequest("Import failed. Make sure the Excel file is correctly formatted.");
            return Results.Ok(new { message = "Materials imported successfully!" });
        })
        .RequireAuthorization("AdminOrPM")
        .DisableAntiforgery();

        group.MapGet("/export", async (IMediator mediator) =>
        {
            var bytes = await mediator.Send(new ExportMaterialsQuery());
            return Results.File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "MaterialMaster.xlsx");
        });
    }
}
