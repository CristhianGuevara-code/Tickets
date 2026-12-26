
using System.ComponentModel.DataAnnotations;

namespace HospitalTickets.Api.DTOs.TicketCategories;

public class CreateTicketCategoryDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }

}
