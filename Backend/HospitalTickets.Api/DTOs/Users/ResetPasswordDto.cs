using System.ComponentModel.DataAnnotations;

namespace HospitalTickets.Api.DTOs.Users;

public class ResetPasswordDto
{
    [Required]
    [StringLength(128, MinimumLength = 12)]
    [DataType(DataType.Password)]
    public string TemporaryPassword { get; set; } = string.Empty;
}