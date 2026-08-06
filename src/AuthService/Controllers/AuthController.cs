using AuthService.Common;
using AuthService.DTOs;
using AuthService.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequestDto request)
    {
        var response = await _authService.RegisterAsync(request);
        return Ok(new ApiResponse<RegisterResponseDto>
        {
            Success = true,
            Message = response.Message,
            Data = response
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto request)
    {
        var response = await _authService.LoginAsync(request);
        return Ok(new ApiResponse<LoginResponseDto>
        {
            Success = true,
            Message = "Login Successfull.",
            Data = response
        });
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshRequestDto request)
    {
        var response = await _authService.RefreshAsync(request);
        return Ok(new ApiResponse<RefreshResponseDto>
        {
            Success = true,
            Message = "Token refreshed successfully.",
            Data = response
        });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(LogoutRequestDto request)
    {
        await _authService.LogoutAsync(request);
        return Ok(new ApiResponse
        {
            Success = true,
            Message = "Logout out successfully.",
        });
    }
}