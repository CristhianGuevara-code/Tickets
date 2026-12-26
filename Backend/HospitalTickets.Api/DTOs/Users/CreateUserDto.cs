
using System.ComponentModel.DataAnnotations;

namespace HospitalTickets.Api.DTOs.Users;

public class CreateUserDto
{
    [Required]
    [StringLength(150, MinimumLength = 3)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public Guid RoleId { get; set; }

    [Required]
    [StringLength(128, MinimumLength = 12)]
    [DataType(DataType.Password)]
    public string TemporaryPassword { get; set; } = string.Empty;
}
