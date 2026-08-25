using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductsApi.Application.DTOs;
using ProductsApi.Application.Interfaces;
using System.Threading.Tasks;

namespace ProductsApi.API.Controllers
{
    [ApiController]
    [Route("api/v1/auth")]
    public class AuthController : ControllerBase
    {
        private readonly ITokenService _tokenService;

        public AuthController(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            string role;
            if (request.Username == "admin" && request.Password == "AdminPass123!")
            {
                role = "Admin";
            }
            else if (request.Username == "user" && request.Password == "UserPass123!")
            {
                role = "User";
            }
            else
            {
                return Unauthorized(new { message = "Invalid username or password." });
            }

            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            var response = await _tokenService.CreateTokensAsync(request.Username, role, ipAddress);
            return Ok(response);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] TokenRequest request)
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            var response = await _tokenService.RotateTokensAsync(request.AccessToken, request.RefreshToken, ipAddress);
            return Ok(response);
        }
    }
}
