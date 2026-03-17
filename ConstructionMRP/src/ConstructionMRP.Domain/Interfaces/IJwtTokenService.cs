using System.Security.Claims;
using ConstructionMRP.Domain.Entities;

namespace ConstructionMRP.Domain.Interfaces;

public interface IJwtTokenService
{
    string GenerateAccessToken(ApplicationUser user);
    RefreshToken GenerateRefreshToken(Guid userId);
    ClaimsPrincipal? ValidateToken(string token);
}
