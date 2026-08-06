using AuthService.Common.Exceptions;
using AuthService.Data;
using AuthService.DTOs;
using AuthService.Entities;
using AuthService.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Services;

public class AuthServiceM : IAuthService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly UserManager<ApplicationUserEntity> _userManager;
    private readonly ITokenService _tokenService;

    public AuthServiceM(ApplicationDbContext context, UserManager<ApplicationUserEntity> userManager,
        ITokenService tokenService)
    {
        _dbContext = context;
        _userManager = userManager;
        _tokenService = tokenService;
    }

    public async Task<RegisterResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);

        if (existingUser != null)
            throw new BadRequestException("Email already registered.");
        var user = new ApplicationUserEntity
        {
            FullName = request.FullName,
            Email = request.Email,
            UserName = request.Email.Split('@')[0]
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            throw new Exception(string.Join(", ", result.Errors.Select(x => x.Description)));

        return new RegisterResponseDto
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email!,
            Message = "User registered successfully"
        };
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null)
            throw new UnauthorizedException("Invalid credentials.");

        var validPassword = await _userManager.CheckPasswordAsync(user, request.Password);

        if (!validPassword)
            throw new UnauthorizedException("Invalid credentials.");

        var token = _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();

        refreshToken.UserId = user.Id;
        user.RefreshTokens.Add(refreshToken);

        await _userManager.UpdateAsync(user);

        return new LoginResponseDto
        {
            AccessToken = token,
            RefreshToken = refreshToken.Token
        };
    }

    public async Task<RefreshResponseDto> RefreshAsync(RefreshRequestDto request)
    {
        var oldRefreshToken = await _dbContext.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken);

        if (oldRefreshToken == null)
            throw new UnauthorizedException("Invalid refresh token.");
        if (oldRefreshToken.IsRevoked)
            throw new UnauthorizedException("Refresh token has been revoked.");
        if (oldRefreshToken.ExpiresAt <= DateTime.UtcNow)
            throw new UnauthorizedException("Refresh token has expired.");

        if (oldRefreshToken.User == null)
            throw new UnauthorizedException("User not found.");

        var user = oldRefreshToken.User;

        var accessToken = _tokenService.GenerateAccessToken(user);
        var newRefreshToken = _tokenService.GenerateRefreshToken();

        newRefreshToken.UserId = user.Id;

        // rotating refresh token.
        oldRefreshToken.IsRevoked = true;
        oldRefreshToken.RevokedAt = DateTime.UtcNow;
        oldRefreshToken.ReplacedByToken = newRefreshToken.Token;

        _dbContext.RefreshTokens.Add(newRefreshToken);
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            throw new Exception(string.Join(", ", result.Errors.Select(x => x.Description)));

        return new RefreshResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshToken.Token
        };
    }

    public async Task LogoutAsync(LogoutRequestDto request)
    {
        var refreshToken = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken);

        if (refreshToken == null)
            throw new UnauthorizedException("Invalid refresh Token.");
        if (refreshToken.IsRevoked)
            throw new UnauthorizedException("Refresh token already revoked.");

        /*
         // This can also be used to reduce information leakage.
         if(refreshToken == null || refreshToken.IsRevoked)
            return;
        */

        refreshToken.IsRevoked = true;
        refreshToken.RevokedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();
    }
}