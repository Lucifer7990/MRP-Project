using MediatR;
using System.Security.Claims;

namespace ConstructionMRP.API.Features.Users;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/users")
            .WithTags("Users")
            .RequireAuthorization("AdminOnly");

        group.MapGet("/", async (IMediator mediator, int page = 1, int pageSize = 20, string? role = null, string? search = null) =>
            Results.Ok(await mediator.Send(new GetUsersQuery(page, pageSize, role, search))));

        group.MapPost("/", async (CreateUserCommand cmd, IMediator mediator) =>
            Results.Ok(await mediator.Send(cmd)));

        group.MapPut("/{id:guid}", async (Guid id, UpdateUserCommand cmd, IMediator mediator) =>
            Results.Ok(await mediator.Send(cmd with { Id = id })));

        group.MapGet("/{id:guid}/projects", async (Guid id, IMediator mediator) =>
            Results.Ok(await mediator.Send(new GetUserProjectsQuery(id))));

        group.MapPost("/{id:guid}/assign-projects", async (Guid id, AssignProjectsRequest req, IMediator mediator, ClaimsPrincipal user) =>
        {
            var adminId = Guid.Parse(user.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!);
            return Results.Ok(await mediator.Send(new AssignProjectsCommand(id, req.ProjectIds, adminId)));
        });
    }
}

public record AssignProjectsRequest(List<Guid> ProjectIds);
