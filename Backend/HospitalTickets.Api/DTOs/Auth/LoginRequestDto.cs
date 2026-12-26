
using System.ComponentModel.DataAnnotations;

namespace HospitalTickets.Api.DTOs.Auth;

public class LoginRequestDto
{
    [Required]
    [EmailAddress]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Password { get; set; } = string.Empty;
}
