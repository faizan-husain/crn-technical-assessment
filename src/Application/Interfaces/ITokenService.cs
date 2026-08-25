using ProductsApi.Application.DTOs;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ProductsApi.Application.Interfaces
{
    public interface ITokenService
    {
        Task<LoginResponse> CreateTokensAsync(string username, string role, string ipAddress);
        Task<LoginResponse> RotateTokensAsync(string accessToken, string refreshToken, string ipAddress);
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    }
}
