
using HospitalTickets.Api.DTOs.Auth;
using HospitalTickets.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace HospitalTickets.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponseDto>> Login(
        [FromBody] LoginRequestDto request)
    {
        var result = await _authService.LoginAsync(request);

        if (result is null)
        {
            return Unauthorized(new
            {
                message = "Correo electrónico o contraseña incorrectos."
            });
        }

        var (response, refreshToken) = result.Value;

        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = !HttpContext.RequestServices
                .GetRequiredService<IWebHostEnvironment>()
                .IsDevelopment(),
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddDays(7),
            Path = "/api/auth"
        };

        Response.Cookies.Append(
            "hospital_refresh_token",
            refreshToken,
            cookieOptions
        );

        return Ok(response);
    }


    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<RefreshTokenResponseDto>> Refresh()
    {
        if (!Request.Cookies.TryGetValue(
            "hospital_refresh_token",
            out var refreshToken))
        {
            return Unauthorized(new
            {
                message = "No se encontró el Refresh Token."
            });
        }

        var result = await _authService.RefreshAsync(refreshToken);

        if (result is null)
        {
            Response.Cookies.Delete(
                "hospital_refresh_token",
                new CookieOptions
                {
                    Path = "/api/auth",
                    Secure = !HttpContext.RequestServices
                        .GetRequiredService<IWebHostEnvironment>()
                        .IsDevelopment(),
                    SameSite = SameSiteMode.Strict,
                    HttpOnly = true
                }
            );

            return Unauthorized(new
            {
                message = "El Refresh Token no es válido o ha expirado."
            });
        }

        var (response, newRefreshToken) = result.Value;

        Response.Cookies.Append(
            "hospital_refresh_token",
            newRefreshToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = !HttpContext.RequestServices
                    .GetRequiredService<IWebHostEnvironment>()
                    .IsDevelopment(),
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(7),
                Path = "/api/auth"
            }
        );

        return Ok(response);
    }


    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout()
    {
        if (Request.Cookies.TryGetValue(
            "hospital_refresh_token",
            out var refreshToken))
        {
            await _authService.LogoutAsync(refreshToken);
        }

        Response.Cookies.Delete(
            "hospital_refresh_token",
            new CookieOptions
            {
                HttpOnly = true,
                Secure = !HttpContext.RequestServices
                    .GetRequiredService<IWebHostEnvironment>()
                    .IsDevelopment(),
                SameSite = SameSiteMode.Strict,
                Path = "/api/auth"
            }
        );

        return Ok(new
        {
            message = "Sesión cerrada correctamente."
        });
    }


}
