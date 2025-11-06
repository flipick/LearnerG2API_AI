using System.Security.Claims;
using CLLearnLiteAPI.Models;
using CLLearnLiteAPI.Repositories;
using CLLearnLiteAPI.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace CLLearnLiteAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{

    private readonly ILoggerManager _logger;
    private readonly IAuthService _authService;
    private readonly IJwtAuthManagerRepository _jwtAuthManagerRepository;
    private readonly JwtTokenConfig _jwtTokenConfig;
    public AccountController(ILoggerManager loggerRepository, IAuthService authService,
                             IJwtAuthManagerRepository jwtAuthManagerRepository, JwtTokenConfig jwtTokenConfig)
    {
        _logger = loggerRepository;
        _authService = authService;
        _jwtAuthManagerRepository = jwtAuthManagerRepository;
        _jwtTokenConfig = jwtTokenConfig;
    }

    [AllowAnonymous]
    [HttpPost("Login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }
        var user = this._authService.IsValidUserCredentials(request.Email, request.Password, "");
        if (user == null)
        {
            return Unauthorized();
        }
        string FirstName = String.IsNullOrEmpty(user.FirstName) ? string.Empty : user.FirstName;
        string LastName = String.IsNullOrEmpty(user.LastName) ? string.Empty : user.LastName;

        string Name = $"{FirstName} {LastName}";
        var claims = new[]
        {
            new Claim(ClaimTypes.Sid,user.LearnerId.ToString()),
            new Claim(ClaimTypes.Sid.ToString(), user.LearnerId.ToString()),
            new Claim(ClaimTypes.Name,Name),
            new Claim(ClaimTypes.Email,user.Email),
            new Claim("LearnerId", user.LearnerId == 0 ? string.Empty : user.LearnerId.ToString()),
            new Claim("TenantId", user.TenantId == 0 ? string.Empty : user.TenantId.ToString()),
            new Claim("Name", Name),
            new Claim(
                "LoginName",
                string.IsNullOrEmpty(user.Email) ? string.Empty : user.Email
            )
        };


        UserClaimData userClaimData = new UserClaimData
        {
            UserId = user.LearnerId.ToString(),
            Name = Name,
            LoginName = string.IsNullOrEmpty(user.Email) ? string.Empty : user.Email

        };
        var jwtResult = _jwtAuthManagerRepository.GenerateTokens(
            request.Email,
            claims,
            DateTime.Now
        );
        _logger.LogInfo($"User [{request.Email}] logged in the system.");
        var jwt = new LoginResult
        {
            LearnerId = user.LearnerId.ToString(),
            Role = "",
            AccessToken = jwtResult.AccessToken,
            RefreshToken = jwtResult.RefreshToken.TokenString,
            UserClaimData = userClaimData
        };
        Response.Cookies.Append("jwt", jwtResult.AccessToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = _jwtTokenConfig.Secure,   // set to true in production (HTTPS only)
            SameSite = SameSiteMode.None,
            Expires = DateTime.UtcNow.AddHours(1)
        });
        var obj = new
        {
            success = true
        };
        _authService.AddAuditLog(user.LearnerId, user.TenantId, "LogIn");
        return Ok(obj);
    }

    [HttpGet("GetCurrentUser")]
    [Authorize]
    public IActionResult GetCurrentUser()
    {

        return Ok(
            new CurrentUser
            {
                Name = User.Identity?.Name,
                Email = User.FindFirst(ClaimTypes.Email).Value,
                LearnerId = User.FindFirst("LearnerId").Value,
                TenantId = User.FindFirst("TenantId").Value,
            }
        );
    }

    [HttpPost("Logout")]
    [AllowAnonymous]
    public IActionResult Logout()
    {
        // optionally "revoke" JWT token on the server side --> add the current token to a block-list
        // https://github.com/auth0/node-jsonwebtoken/issues/375
        var userName = User.Identity?.Name;
        if (!string.IsNullOrEmpty(userName))
        {
            int LearnerId = Convert.ToInt32(User.FindFirst("LearnerId").Value);
            int TenantId = Convert.ToInt32(User.FindFirst("TenantId").Value);
            _authService.AddAuditLog(LearnerId, TenantId, "LogOut");
        }
        _jwtAuthManagerRepository.RemoveRefreshTokenByUserName(userName);
        _logger.LogInfo($"User [{userName}] logged out the system.");        
        Response.Cookies.Delete("jwt");
        return Ok(new { message = "Logged out successfully" });

    }

    [HttpPost("RefreshToken")]
    [Authorize]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        try
        {
            var userName = User.Identity?.Name;
            _logger.LogInfo($"User [{userName}] is trying to refresh JWT token.");
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return Unauthorized();
            }
            var accessToken = await HttpContext.GetTokenAsync("Bearer", "access_token");
            var jwtResult = _jwtAuthManagerRepository.Refresh(
                request.RefreshToken,
                accessToken,
                DateTime.Now
            );
            _logger.LogInfo($"User [{userName}] has refreshed JWT token.");

            Response.Cookies.Append("jwt", jwtResult.AccessToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = false,   // set to true in production (HTTPS only)
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddMinutes(30)
            });
            return Ok("Login Successfullly.");
        }
        catch (SecurityTokenException e)
        {
            return Unauthorized(e.Message); // return 401 so that the client side can redirect the user to login page
        }
    }

    [HttpPost("UpdateLoginTime")]
    public IActionResult UpdateLoginTime([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }
        this._authService.UpdateLoginTime(request.Email);
       
        return Ok();
    }

}