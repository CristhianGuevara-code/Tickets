
namespace HospitalTickets.Api.DTOs.Auth;

public class RefreshTokenResponseDto
{
    public string AccessToken { get; set; } = string.Empty;

    public DateTime AccessTokenExpiresAt { get; set; }

    public string TokenType { get; set; } = "Bearer";
}
