
using HospitalTickets.Api.Data;
using HospitalTickets.Api.DTOs.Auth;
using HospitalTickets.Api.Entities;
using HospitalTickets.Api.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace HospitalTickets.Api.Services;

public class AuthService
{
    private readonly AppDbContext _context;
    private readonly PasswordService _passwordService;
    private readonly JwtTokenService _jwtTokenService;
    private readonly RefreshTokenService _refreshTokenService;
    private readonly JwtSettings _jwtSettings;

    public AuthService(
        AppDbContext context,
        PasswordService passwordService,
        JwtTokenService jwtTokenService,
        RefreshTokenService refreshTokenService,
        IOptions<JwtSettings> jwtOptions)
    {
        _context = context;
        _passwordService = passwordService;
        _jwtTokenService = jwtTokenService;
        _refreshTokenService = refreshTokenService;
        _jwtSettings = jwtOptions.Value;
    }

    public async Task<(LoginResponseDto Response, string RefreshToken)?>
        LoginAsync(LoginRequestDto request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _context.Users
            .Include(user => user.Role)
            .FirstOrDefaultAsync(user => user.Email == email);

        if (user is null ||
            !user.IsActive ||
            !user.Role.IsActive)
        {
            return null;
        }

        var passwordIsValid = _passwordService.VerifyPassword(
            user,
            user.PasswordHash,
            request.Password
        );

        if (!passwordIsValid)
        {
            return null;
        }

        var accessToken = _jwtTokenService.GenerateAccessToken(user);

        var accessTokenExpiresAt = DateTime.UtcNow.AddMinutes(
            _jwtSettings.AccessTokenExpirationMinutes
        );

        var refreshToken = _refreshTokenService.GenerateToken();

        var refreshTokenEntity = new RefreshTokenEntity
        {
            UserId = user.Id,
            TokenHash = _refreshTokenService.HashToken(refreshToken),
            ExpiresAt = DateTime.UtcNow.AddDays(
                _jwtSettings.RefreshTokenExpirationDays
            ),
            CreatedAt = DateTime.UtcNow
        };

        _context.RefreshTokens.Add(refreshTokenEntity);

        await _context.SaveChangesAsync();

        var response = new LoginResponseDto
        {
            AccessToken = accessToken,
            AccessTokenExpiresAt = accessTokenExpiresAt,
            TokenType = "Bearer",
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role.Name,
            MustChangePassword = user.MustChangePassword
        };

        return (response, refreshToken);
    }

    public async Task<(RefreshTokenResponseDto Response, string RefreshToken)?>
        RefreshAsync(string refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return null;
        }

        var tokenHash = _refreshTokenService.HashToken(refreshToken);

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var storedToken = await _context.RefreshTokens
            .Include(token => token.User)
                .ThenInclude(user => user.Role)
            .FirstOrDefaultAsync(token => token.TokenHash == tokenHash);

        if (storedToken is null ||
            storedToken.RevokedAt.HasValue ||
            storedToken.ExpiresAt <= DateTime.UtcNow ||
            !storedToken.User.IsActive ||
            !storedToken.User.Role.IsActive)
        {
            return null;
        }

        var newRefreshToken = _refreshTokenService.GenerateToken();

        storedToken.RevokedAt = DateTime.UtcNow;

        var newTokenEntity = new RefreshTokenEntity
        {
            UserId = storedToken.UserId,
            TokenHash = _refreshTokenService.HashToken(newRefreshToken),
            ExpiresAt = DateTime.UtcNow.AddDays(
                _jwtSettings.RefreshTokenExpirationDays
            ),
            CreatedAt = DateTime.UtcNow
        };

        _context.RefreshTokens.Add(newTokenEntity);

        var accessToken = _jwtTokenService.GenerateAccessToken(
            storedToken.User
        );

        var expiresAt = DateTime.UtcNow.AddMinutes(
            _jwtSettings.AccessTokenExpirationMinutes
        );

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        var response = new RefreshTokenResponseDto
        {
            AccessToken = accessToken,
            AccessTokenExpiresAt = expiresAt,
            TokenType = "Bearer"
        };

        return (response, newRefreshToken);
    }


public async Task<bool> LogoutAsync(string refreshToken)
{
    if (string.IsNullOrWhiteSpace(refreshToken))
    {
        return false;
    }

    var tokenHash = _refreshTokenService.HashToken(refreshToken);

    var storedToken = await _context.RefreshTokens
        .FirstOrDefaultAsync(token => token.TokenHash == tokenHash);

    if (storedToken is null || storedToken.RevokedAt.HasValue)
    {
        return false;
    }

    storedToken.RevokedAt = DateTime.UtcNow;

    await _context.SaveChangesAsync();

    return true;
}

}
