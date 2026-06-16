using Microsoft.AspNetCore.Mvc;
using Interfaces;
using BearingBankAPI.Service;
using BearingBankRepository;
using DataTransferObjects;
using System.Security.Cryptography;
using System.Text;

namespace BearingBankAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RefreshController : ControllerBase
    {
        private readonly RefreshTokenService _refreshTokenService;
        private readonly RefreshTokenRepository _refreshTokenRepo; // for RotateAsync
        private readonly TokenService _tokenService;
        private readonly ILogger<RefreshController> _logger;

        public RefreshController(
            RefreshTokenService refreshTokenService,
            RefreshTokenRepository refreshTokenRepo,
            TokenService tokenService,
            ILogger<RefreshController> logger)
        {
            _refreshTokenService = refreshTokenService;
            _refreshTokenRepo = refreshTokenRepo;
            _tokenService = tokenService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Refresh()
        {
            var rawToken = Request.Cookies["refreshToken"];
            if (string.IsNullOrEmpty(rawToken))
                return Unauthorized(new { error = "No refresh token provided." });

            var hash = HashToken(rawToken);
            var stored = await _refreshTokenService.GetByHashAsync(hash);

            if (stored is null)
                return Unauthorized(new { error = "Invalid refresh token." });

            if (stored.IsRevoked)
            {
                _logger.LogWarning("Revoked refresh token reuse detected for user {UserId}.", stored.UserId);
                await _refreshTokenService.RevokeAllForUserAsync(stored.UserId);
                return Unauthorized(new { error = "Invalid refresh token." });
            }

            if (stored.ExpiresAt < DateTime.UtcNow)
                return Unauthorized(new { error = "Refresh token expired." });

            var newAccessToken = _tokenService.GenerateAccessToken(stored.UserId.ToString());
            var newRefreshToken = _tokenService.GenerateRefreshToken();
            var newHash = HashToken(newRefreshToken);

            await _refreshTokenRepo.RotateAsync(hash, new RefreshTokenDto
            {
                TokenHash = newHash,
                UserId = stored.UserId,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                IsRevoked = false,
                CreatedByIp = GetClientIp()
            });

            Response.Cookies.Append("refreshToken", newRefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            });

            return Ok(new { accessToken = newAccessToken });
        }

        private static string HashToken(string token)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
            return Convert.ToHexString(bytes).ToLower();
        }

        private string GetClientIp()
        {
            var forwarded = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwarded))
                return forwarded.Split(',')[0].Trim();
            return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        }
    }
}