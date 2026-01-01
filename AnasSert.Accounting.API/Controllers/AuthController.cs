using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthenticationService _authService;

        public AuthController(IAuthenticationService authService)
        {
            _authService = authService;
        }

        private string GetRealIPAddress()
        {
            // Check for X-Forwarded-For header first (for reverse proxies)
            var forwardedFor = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwardedFor))
            {
                // X-Forwarded-For can contain multiple IPs, take the first one
                var ip = forwardedFor.Split(',').First().Trim();
                if (!string.IsNullOrEmpty(ip) && ip != "::1" && ip != "127.0.0.1" && ip != "localhost")
                {
                    return ip;
                }
            }

            // Check for X-Real-IP header
            var realIp = HttpContext.Request.Headers["X-Real-IP"].FirstOrDefault();
            if (!string.IsNullOrEmpty(realIp) && realIp != "::1" && realIp != "127.0.0.1" && realIp != "localhost")
            {
                return realIp;
            }

            // Fallback to RemoteIpAddress
            var remoteIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            if (!string.IsNullOrEmpty(remoteIp) && remoteIp != "::1" && remoteIp != "127.0.0.1" && remoteIp != "localhost")
            {
                return remoteIp;
            }

            // Default fallback
            return "127.0.0.1";
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponseDto>> Login(LoginRequestDto request)
        {
            try
            {
                var ipAddress = GetRealIPAddress();
                var userAgent = HttpContext.Request.Headers["User-Agent"].ToString();
                var result = await _authService.LoginAsync(request, ipAddress, userAgent);
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<UserDto>> Register(RegisterRequestDto request)
        {
            try
            {
                var ipAddress = GetRealIPAddress();
                var userAgent = HttpContext.Request.Headers["User-Agent"].ToString();
                var result = await _authService.RegisterAsync(request, ipAddress, userAgent);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<ActionResult> ChangePassword([FromQuery] int userId, ChangePasswordDto request)
        {
            try
            {
                var ipAddress = GetRealIPAddress();
                var userAgent = HttpContext.Request.Headers["User-Agent"].ToString();
                await _authService.ChangePasswordAsync(userId, request, ipAddress, userAgent);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("validate-token")]
        [AllowAnonymous]
        public async Task<ActionResult<bool>> ValidateToken([FromBody] string token)
        {
            var isValid = await _authService.ValidateTokenAsync(token);
            return Ok(isValid);
        }
    }
}









