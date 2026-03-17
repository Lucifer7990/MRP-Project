using MediatR;
using ConstructionMRP.API.Common.Middleware;

namespace ConstructionMRP.API.Features.Auth;

// Commands
public record LoginCommand(string Email, string Password) : IRequest<ApiResponse<LoginResponse>>;
public record RefreshTokenCommand(string RefreshToken) : IRequest<ApiResponse<TokenResponse>>;
public record LogoutCommand(string RefreshToken) : IRequest<ApiResponse<bool>>;
public record ChangePasswordCommand(Guid UserId, string CurrentPassword, string NewPassword) : IRequest<ApiResponse<bool>>;
public record ForgotPasswordCommand(string Email) : IRequest<ApiResponse<bool>>;
public record ResetPasswordCommand(string Email, string Otp, string NewPassword) : IRequest<ApiResponse<bool>>;
