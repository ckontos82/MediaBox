using MediaBox.Data;
using MediaBox.DTOs;
using MediaBox.Models;
using MediaBox.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MediaBox.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly ITokenService _tokenService;
    private readonly AppDbContext _db;

    public AuthController(UserManager<AppUser> userManager,
                          SignInManager<AppUser> signInManager,
                          ITokenService tokenService,
                          AppDbContext db)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
        _db = db;
    }

    [HttpPost("register")]
    public async Task<ActionResult<TokenResponse>> Register(RegisterRequest req)
    {
        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            UserName = req.Username,
            DisplayName = req.DisplayName ?? req.Username
        };

        var result = await _userManager.CreateAsync(user, req.Password);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        var roles = await _userManager.GetRolesAsync(user);
        var access = _tokenService.CreateAccessToken(user, roles);
        var (refresh, expires) = _tokenService.CreateRefreshToken();

        _db.RefreshTokens.Add(new RefreshToken
        {
            Token = refresh,
            UserId = user.Id,
            ExpiresUtc = expires,
            CreatedByIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown"
        });
        await _db.SaveChangesAsync();

        return Ok(new TokenResponse(access, refresh));
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login(LoginRequest req)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(u => u.UserName == req.Username);
        if (user == null) return Unauthorized();

        var ok = await _userManager.CheckPasswordAsync(user, req.Password);
        if (!ok) return Unauthorized();

        var roles = await _userManager.GetRolesAsync(user);
        var access = _tokenService.CreateAccessToken(user, roles);
        var (refresh, expires) = _tokenService.CreateRefreshToken();

        _db.RefreshTokens.Add(new RefreshToken
        {
            Token = refresh,
            UserId = user.Id,
            ExpiresUtc = expires,
            CreatedByIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown"
        });
        await _db.SaveChangesAsync();

        return Ok(new TokenResponse(access, refresh));
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<TokenResponse>> Refresh(RefreshRequest req)
    {
        var rt = await _db.RefreshTokens
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Token == req.RefreshToken);

        if (rt == null || !rt.IsActive)
            return Unauthorized("Invalid or expired refresh token.");

        rt.RevokedUtc = DateTime.UtcNow;
        rt.ReplacedByToken = Guid.NewGuid().ToString();

        var (newRefresh, newExpires) = _tokenService.CreateRefreshToken();
        _db.RefreshTokens.Add(new RefreshToken
        {
            Token = newRefresh,
            UserId = rt.UserId,
            ExpiresUtc = newExpires,
            CreatedByIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown"
        });

        var roles = await _userManager.GetRolesAsync(rt.User);
        var newAccess = _tokenService.CreateAccessToken(rt.User, roles);

        await _db.SaveChangesAsync();

        return Ok(new TokenResponse(newAccess, newRefresh));
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshRequest req)
    {
        var rt = await _db.RefreshTokens.FirstOrDefaultAsync(x => x.Token == req.RefreshToken);
        if (rt != null && rt.IsActive)
        {
            rt.RevokedUtc = DateTime.UtcNow;
            rt.RevokedByIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            await _db.SaveChangesAsync();
        }
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<object>> Me()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var guid = Guid.Parse(userId);
        var user = await _userManager.FindByIdAsync(guid.ToString());
        if (user == null) return NotFound();

        var roles = await _userManager.GetRolesAsync(user);
        return Ok(new { user.Id, user.UserName, user.DisplayName, roles });
    }
}
