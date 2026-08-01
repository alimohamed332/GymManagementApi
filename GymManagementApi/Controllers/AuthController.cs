using System.Security.Claims;
using GymManagementApi.DTOs.Auth;
using GymManagementApi.DTOs.Common;
using GymManagementApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Login([FromBody] LoginRequestDto request)
    {
        var result = await _authService.LoginAsync(request.Email, request.Password);

        if (result is null)
        {
            return Unauthorized(ApiResponse<LoginResponseDto>.Error("Invalid email or password"));
        }

        return Ok(ApiResponse<LoginResponseDto>.Ok(result, "Logged in successfully"));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetCurrentUser()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();

        var user = await _authService.GetUserByIdAsync(userId);
        if (user is null) return Unauthorized();

        return Ok(ApiResponse<UserDto>.Ok(user));
    }

    //[HttpPost("logout")]
    //[Authorize]
    //public IActionResult Logout()
    //{
    //    return Ok(ApiResponse<object>.MessageOnly("Logged out successfully"));
    //}
}
