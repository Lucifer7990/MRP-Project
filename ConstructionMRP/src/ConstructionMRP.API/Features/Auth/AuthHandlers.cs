using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ConstructionMRP.API.Common.Middleware;
using ConstructionMRP.API.Infrastructure;
using ConstructionMRP.API.Infrastructure.Persistence;
using ConstructionMRP.Domain.Entities;
using ConstructionMRP.Domain.Interfaces;

namespace ConstructionMRP.API.Features.Auth;

public class LoginCommandHandler : IRequestHandler<LoginCommand, ApiResponse<LoginResponse>>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenService _jwtService;
    private readonly AppDbContext _db;

    public LoginCommandHandler(UserManager<ApplicationUser> userManager, IJwtTokenService jwtService, AppDbContext db)
    {
        _userManager = userManager;
        _jwtService = jwtService;
        _db = db;
    }

    public async Task<ApiResponse<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null || !user.IsActive)
            throw new UnauthorizedAccessException("Invalid credentials.");

        var isValid = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!isValid)
            throw new UnauthorizedAccessException("Invalid credentials.");

        var accessToken = _jwtService.GenerateAccessToken(user);
        var refreshToken = _jwtService.GenerateRefreshToken(user.Id);

        _db.RefreshTokens.Add(refreshToken);
        await _db.SaveChangesAsync(cancellationToken);

        return new ApiResponse<LoginResponse>(new LoginResponse(
            accessToken,
            refreshToken.Token,
            new UserDto(user.Id, user.FullName, user.Email!, user.Role.ToString())
        ));
    }
}

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, ApiResponse<TokenResponse>>
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenService _jwtService;

    public RefreshTokenCommandHandler(AppDbContext db, UserManager<ApplicationUser> userManager, IJwtTokenService jwtService)
    {
        _db = db;
        _userManager = userManager;
        _jwtService = jwtService;
    }

    public async Task<ApiResponse<TokenResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var storedToken = await _db.RefreshTokens
            .FirstOrDefaultAsync(t => t.Token == request.RefreshToken && !t.IsRevoked, cancellationToken);

        if (storedToken == null || storedToken.ExpiresAt < DateTime.UtcNow)
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");

        var user = await _userManager.FindByIdAsync(storedToken.UserId.ToString());
        if (user == null || !user.IsActive)
            throw new UnauthorizedAccessException("User not found.");

        // Revoke old token and issue new pair
        storedToken.IsRevoked = true;
        var newRefresh = _jwtService.GenerateRefreshToken(user.Id);
        storedToken.ReplacedByToken = newRefresh.Token;
        _db.RefreshTokens.Add(newRefresh);
        await _db.SaveChangesAsync(cancellationToken);

        var newAccess = _jwtService.GenerateAccessToken(user);
        return new ApiResponse<TokenResponse>(new TokenResponse(newAccess, newRefresh.Token));
    }
}

public class LogoutCommandHandler : IRequestHandler<LogoutCommand, ApiResponse<bool>>
{
    private readonly AppDbContext _db;

    public LogoutCommandHandler(AppDbContext db) => _db = db;

    public async Task<ApiResponse<bool>> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var token = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.Token == request.RefreshToken, cancellationToken);
        if (token != null)
        {
            token.IsRevoked = true;
            await _db.SaveChangesAsync(cancellationToken);
        }
        return new ApiResponse<bool>(true);
    }
}

public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, ApiResponse<bool>>
{
    private readonly UserManager<ApplicationUser> _userManager;

    public ChangePasswordCommandHandler(UserManager<ApplicationUser> userManager) => _userManager = userManager;

    public async Task<ApiResponse<bool>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId.ToString());
        if (user == null) throw new KeyNotFoundException("User not found.");

        var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));

        return new ApiResponse<bool>(true);
    }
}

public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, ApiResponse<bool>>
{
    public Task<ApiResponse<bool>> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        // TODO: Generate OTP and send email in Phase 1 extension
        // For MVP: just return success
        return Task.FromResult(new ApiResponse<bool>(true));
    }
}

public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, ApiResponse<bool>>
{
    public Task<ApiResponse<bool>> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        // TODO: Validate OTP and reset password
        return Task.FromResult(new ApiResponse<bool>(true));
    }
}
