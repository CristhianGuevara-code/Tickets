
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalTickets.Api.Entities;

[Table("ticket_activities")]
public class TicketActivityEntity
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [Column("ticket_id")]
    public Guid TicketId { get; set; }

    [Required]
    [Column("user_id")]
    public Guid UserId { get; set; }

    [Required]
    [Column("activity_type")]
    [StringLength(50)]
    public string ActivityType { get; set; } = string.Empty;

    [Required]
    [Column("description")]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Column("old_value")]
    [StringLength(500)]
    public string? OldValue { get; set; }

    [Column("new_value")]
    [StringLength(500)]
    public string? NewValue { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [ForeignKey(nameof(TicketId))]
    public TicketEntity Ticket { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity User { get; set; } = null!;
}
