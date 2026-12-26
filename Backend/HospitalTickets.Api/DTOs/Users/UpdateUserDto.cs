
using System.ComponentModel.DataAnnotations;

namespace HospitalTickets.Api.DTOs.Users;

public class UpdateUserDto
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
}
