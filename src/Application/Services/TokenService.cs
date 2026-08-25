using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ProductsApi.Application.DTOs;
using ProductsApi.Application.Interfaces;
using ProductsApi.Domain.Entities;
using ProductsApi.Domain.Exceptions;
using ProductsApi.Infrastructure.Data;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ProductsApi.Application.Services
{
    public class TokenService : ITokenService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;

        public TokenService(IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }

        public async Task<LoginResponse> CreateTokensAsync(string username, string role, string ipAddress)
        {
            var accessToken = GenerateAccessToken(username, role);
            var refreshTokenString = GenerateRefreshTokenString();

            var days = int.TryParse(_configuration["JwtSettings:RefreshTokenLifetimeDays"], out var d) ? d : 7;
            var refreshToken = new RefreshToken
            {
                Token = refreshTokenString,
                Expires = DateTime.UtcNow.AddDays(days),
                Created = DateTime.UtcNow,
                CreatedByIp = ipAddress,
                UserId = username
            };

            await _unitOfWork.RefreshTokens.AddAsync(refreshToken);
            await _unitOfWork.CompleteAsync();

            return new LoginResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshTokenString
            };
        }

        public async Task<LoginResponse> RotateTokensAsync(string accessToken, string refreshToken, string ipAddress)
        {
            var principal = GetPrincipalFromExpiredToken(accessToken);
            var username = principal.Identity?.Name ?? principal.FindFirst(ClaimTypes.Name)?.Value;
            var role = principal.FindFirst(ClaimTypes.Role)?.Value ?? "User";

            if (string.IsNullOrEmpty(username))
            {
                throw new ValidationAppException(new System.Collections.Generic.Dictionary<string, string[]>
                {
                    { "Token", new[] { "Invalid access token structure." } }
                });
            }

            var tokens = await _unitOfWork.RefreshTokens.FindAsync(t => t.Token == refreshToken);
            var tokenEntity = tokens.FirstOrDefault();

            if (tokenEntity == null || !tokenEntity.IsActive || tokenEntity.UserId != username)
            {
                throw new ValidationAppException(new System.Collections.Generic.Dictionary<string, string[]>
                {
                    { "RefreshToken", new[] { "Invalid or inactive refresh token." } }
                });
            }

            var newAccessToken = GenerateAccessToken(username, role);
            var newRefreshTokenString = GenerateRefreshTokenString();

            tokenEntity.Revoked = DateTime.UtcNow;
            tokenEntity.RevokedByIp = ipAddress;
            tokenEntity.ReplacedByToken = newRefreshTokenString;
            _unitOfWork.RefreshTokens.Update(tokenEntity);

            var days = int.TryParse(_configuration["JwtSettings:RefreshTokenLifetimeDays"], out var d) ? d : 7;
            var newRefreshToken = new RefreshToken
            {
                Token = newRefreshTokenString,
                Expires = DateTime.UtcNow.AddDays(days),
                Created = DateTime.UtcNow,
                CreatedByIp = ipAddress,
                UserId = username
            };

            await _unitOfWork.RefreshTokens.AddAsync(newRefreshToken);
            await _unitOfWork.CompleteAsync();

            return new LoginResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshTokenString
            };
        }

        public ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var secret = _configuration["JwtSettings:Secret"] ?? "DefaultSecretKeyForProductsApiCRUD2026!!";
            var key = Encoding.ASCII.GetBytes(secret);
            
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateLifetime = false
            };

            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);
            if (securityToken is not JwtSecurityToken jwtSecurityToken || 
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new SecurityTokenException("Invalid token");
            }

            return principal;
        }

        private string GenerateAccessToken(string username, string role)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var secret = _configuration["JwtSettings:Secret"] ?? "DefaultSecretKeyForProductsApiCRUD2026!!";
            var key = Encoding.ASCII.GetBytes(secret);
            
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role)
            };

            var minutes = int.TryParse(_configuration["JwtSettings:TokenLifetimeMinutes"], out var m) ? m : 15;
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(minutes),
                Issuer = _configuration["JwtSettings:Issuer"] ?? "ProductsApi",
                Audience = _configuration["JwtSettings:Audience"] ?? "ProductsApiUsers",
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private string GenerateRefreshTokenString()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
    }
}
