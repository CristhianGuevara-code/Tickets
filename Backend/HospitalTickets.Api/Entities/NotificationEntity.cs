
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalTickets.Api.Entities;

[Table("notifications")]
public class NotificationEntity
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [Column("user_id")]
    public Guid UserId { get; set; }

    [Column("ticket_id")]
    public Guid? TicketId { get; set; }

    [Required]
    [Column("title")]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Column("message")]
    [StringLength(1000)]
    public string Message { get; set; } = string.Empty;

    [Required]
    [Column("type")]
    [StringLength(50)]
    public string Type { get; set; } = string.Empty;

    [Column("is_read")]
    public bool IsRead { get; set; } = false;

    [Column("read_at")]
    public DateTime? ReadAt { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [ForeignKey(nameof(UserId))]
    public UserEntity User { get; set; } = null!;

    [ForeignKey(nameof(TicketId))]
    public TicketEntity? Ticket { get; set; }
}
