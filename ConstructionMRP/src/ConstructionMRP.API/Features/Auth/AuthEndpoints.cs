using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ConstructionMRP.API.Features.Auth;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/auth").WithTags("Auth");

        group.MapPost("/login", async (LoginRequest req, IMediator mediator) =>
        {
            var result = await mediator.Send(new LoginCommand(req.Email, req.Password));
            return Results.Ok(result);
        }).AllowAnonymous();

        group.MapPost("/refresh", async (RefreshTokenRequest req, IMediator mediator) =>
        {
            var result = await mediator.Send(new RefreshTokenCommand(req.RefreshToken));
            return Results.Ok(result);
        }).AllowAnonymous();

        group.MapPost("/logout", async (LogoutCommand req, IMediator mediator) =>
        {
            var result = await mediator.Send(req);
            return Results.Ok(result);
        }).RequireAuthorization();

        group.MapPut("/change-password", async (
            ChangePasswordRequest req,
            IMediator mediator,
            ClaimsPrincipal user) =>
        {
            var userId = Guid.Parse(user.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!);
            var result = await mediator.Send(new ChangePasswordCommand(userId, req.CurrentPassword, req.NewPassword));
            return Results.Ok(result);
        }).RequireAuthorization();

        group.MapPost("/forgot-password", async (ForgotPasswordRequest req, IMediator mediator) =>
        {
            var result = await mediator.Send(new ForgotPasswordCommand(req.Email));
            return Results.Ok(result);
        }).AllowAnonymous();

        group.MapPost("/reset-password", async (ResetPasswordRequest req, IMediator mediator) =>
        {
            var result = await mediator.Send(new ResetPasswordCommand(req.Email, req.Otp, req.NewPassword));
            return Results.Ok(result);
        }).AllowAnonymous();
    }
}
