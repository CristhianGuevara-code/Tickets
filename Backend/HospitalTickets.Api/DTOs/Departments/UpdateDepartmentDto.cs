
using System.ComponentModel.DataAnnotations;

namespace HospitalTickets.Api.DTOs.Departments;

public class UpdateDepartmentDto
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }

    [StringLength(200)]
    public string? Location { get; set; }
}
