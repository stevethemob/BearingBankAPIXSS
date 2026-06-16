using BearingBankAPI.Service;
using DataTransferObjects;
using DomainModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Services;
using System.Text.RegularExpressions;

namespace BearingBankAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LoginController : ControllerBase
    {
        private const int MaxAttempts = 5;
        private const int LockoutMinutes = 5;
        private const int MinDelayMs = 800;
        private const int MaxPasswordLength = 128;

        private readonly UserService _userService;
        private readonly IMemoryCache _cache;
        private readonly ILogger<LoginController> _logger;
        private readonly TokenService _tokenService;
        private readonly RefreshTokenService _refreshTokenService;

        public LoginController(
            UserService userService,
            IMemoryCache cache,
            ILogger<LoginController> logger,
            TokenService tokenService,
            RefreshTokenService refreshTokenService)
        {
            _userService = userService;
            _cache = cache;
            _logger = logger;
            _tokenService = tokenService;
            _refreshTokenService = refreshTokenService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(typeof(object), 401)]
        [ProducesResponseType(typeof(object), 429)]
        public async Task<IActionResult> Login([FromBody] User userLoginRequest)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                if (userLoginRequest is null ||
                    string.IsNullOrWhiteSpace(userLoginRequest.Password))
                {
                    return Unauthorized(new { error = "Invalid credentials." });
                }

                if (userLoginRequest.Password.Length > MaxPasswordLength)
                    return Unauthorized(new { error = "Invalid credentials." });

                if (!IsValidInput(userLoginRequest.Password))
                    return Unauthorized(new { error = "Invalid credentials." });

                var clientIp = GetClientIp();
                var cacheKey = $"login_attempts:{clientIp}";
                var lockoutKey = $"login_lockout:{clientIp}";

                if (_cache.TryGetValue(lockoutKey, out DateTimeOffset lockedUntil))
                {
                    var secondsLeft = (int)Math.Ceiling((lockedUntil - DateTimeOffset.UtcNow).TotalSeconds);
                    if (secondsLeft > 0)
                    {
                        _logger.LogWarning("Locked-out IP {IP} attempted login.", clientIp);
                        await PadResponseTime(stopwatch, MinDelayMs);
                        return StatusCode(429, new { error = $"Too many failed attempts. Try again in {secondsLeft}s." });
                    }
                }

                bool success = _userService.Login(userLoginRequest.Id, userLoginRequest.Password);

                if (!success)
                {
                    var attempts = _cache.GetOrCreate(cacheKey, entry =>
                    {
                        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(LockoutMinutes);
                        return 0;
                    });

                    attempts++;
                    _cache.Set(cacheKey, attempts,
                        TimeSpan.FromMinutes(LockoutMinutes));

                    _logger.LogWarning(
                        "Failed login attempt {Count}/{Max} from IP {IP}.",
                        attempts, MaxAttempts, clientIp);

                    if (attempts >= MaxAttempts)
                    {
                        var lockoutExpiry = DateTimeOffset.UtcNow.AddMinutes(LockoutMinutes);
                        _cache.Set(lockoutKey, lockoutExpiry,
                            TimeSpan.FromMinutes(LockoutMinutes));

                        _logger.LogWarning("IP {IP} locked out after {Max} failed attempts.", clientIp, MaxAttempts);

                        await PadResponseTime(stopwatch, MinDelayMs);
                        return StatusCode(429, new { error = $"Too many failed attempts. Try again in {LockoutMinutes * 60}s." });
                    }

                    await PadResponseTime(stopwatch, MinDelayMs);

                    return Unauthorized(new { error = "Invalid credentials." });
                }

                _cache.Remove(cacheKey);
                _cache.Remove(lockoutKey);

                _logger.LogInformation("Successful login for ID {Id} from IP {IP}.",
    userLoginRequest.Id, clientIp);

                var accessToken = _tokenService.GenerateAccessToken(userLoginRequest.Id.ToString());
                var refreshToken = _tokenService.GenerateRefreshToken();

                await _refreshTokenService.SaveAsync(new RefreshTokenDto
                {
                    TokenHash = _tokenService.HashToken(refreshToken),
                    UserId = userLoginRequest.Id,
                    ExpiresAt = DateTime.UtcNow.AddDays(7),
                    IsRevoked = false,
                    CreatedByIp = clientIp
                });

                Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTimeOffset.UtcNow.AddDays(7)
                });

                await PadResponseTime(stopwatch, MinDelayMs);

                return Ok(new { success = true, accessToken });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during login.");
                await PadResponseTime(stopwatch, MinDelayMs);
                return StatusCode(500, new { error = "An unexpected error occurred." });
            }
        }
        private static async Task PadResponseTime(
            System.Diagnostics.Stopwatch sw, int minMs)
        {
            sw.Stop();
            var remaining = minMs - (int)sw.ElapsedMilliseconds;
            if (remaining > 0)
                await Task.Delay(remaining);
        }

        private static bool IsValidInput(string value)
        {
            return !Regex.IsMatch(value, @"[<>""'`;=\-\-\/\*]");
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