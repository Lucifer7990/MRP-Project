using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using ConstructionMRP.Domain.Entities;
using ConstructionMRP.Domain.Interfaces;
using ConstructionMRP.API.Infrastructure.Persistence;

namespace ConstructionMRP.API.Infrastructure;



public class JwtTokenService : IJwtTokenService
{
    private readonly IConfiguration _config;
    private readonly RsaSecurityKey _privateKey;
    private readonly RsaSecurityKey _publicKey;

    public JwtTokenService(IConfiguration config)
    {
        _config = config;

        // Load or generate RSA keys
        var rsa = RSA.Create(2048);
        var privateKeyPath = config["Jwt:PrivateKeyPath"];
        var publicKeyPath = config["Jwt:PublicKeyPath"];

        if (privateKeyPath != null && File.Exists(privateKeyPath))
        {
            rsa.ImportFromPem(File.ReadAllText(privateKeyPath));
        }
        else if (privateKeyPath != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(privateKeyPath)!);
            File.WriteAllText(privateKeyPath, rsa.ExportRSAPrivateKeyPem());
        }

        _privateKey = new RsaSecurityKey(rsa);
        _publicKey = new RsaSecurityKey(RSA.Create());
        // In dev, we use the same RSA for both sign/validate
        _publicKey = _privateKey;
    }

    public string GenerateAccessToken(ApplicationUser user)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? ""),
            new(JwtRegisteredClaimNames.Name, user.FullName),
            new(ClaimTypes.Role, user.Role.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
        };

        var expiryMinutes = int.Parse(_config["Jwt:AccessTokenExpiryMinutes"] ?? "30");
        var credentials = new SigningCredentials(_privateKey, SecurityAlgorithms.RsaSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public RefreshToken GenerateRefreshToken(Guid userId)
    {
        var expiryDays = int.Parse(_config["Jwt:RefreshTokenExpiryDays"] ?? "7");
        return new RefreshToken
        {
            UserId = userId,
            Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
            ExpiresAt = DateTime.UtcNow.AddDays(expiryDays)
        };
    }

    public ClaimsPrincipal? ValidateToken(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        try
        {
            return handler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = _config["Jwt:Issuer"],
                ValidateAudience = true,
                ValidAudience = _config["Jwt:Audience"],
                ValidateLifetime = false, // allow expired tokens for refresh
                IssuerSigningKey = _publicKey,
                ValidateIssuerSigningKey = true,
            }, out _);
        }
        catch { return null; }
    }
}
