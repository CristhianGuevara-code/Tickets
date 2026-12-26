
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalTickets.Api.Entities;

[Table("tickets")]
public class TicketEntity
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [Column("ticket_number")]
    [StringLength(30, MinimumLength = 1)]
    public string TicketNumber { get; set; } = string.Empty;

    [Required]
    [Column("department_id")]
    public Guid DepartmentId { get; set; }

    [Required]
    [Column("status_id")]
    public Guid StatusId { get; set; }

    [Required]
    [Column("category_id")]
    public Guid CategoryId { get; set; }

    [Column("asset_id")]
    public Guid? AssetId { get; set; }

    [Required]
    [Column("created_by_user_id")]
    public Guid CreatedByUserId { get; set; }

    [Column("assigned_technician_id")]
    public Guid? AssignedTechnicianId { get; set; }

    [Required]
    [Column("title")]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Column("description")]
    [StringLength(2000, MinimumLength = 3)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Column("requester_name")]
    [StringLength(150)]
    public string RequesterName { get; set; } = string.Empty;

    [Column("requester_contact")]
    [StringLength(100)]
    public string? RequesterContact { get; set; }

    [Required]
    [Column("priority")]
    [StringLength(30, MinimumLength = 1)]
    public string Priority { get; set; } = string.Empty;

    [Required]
    [Column("source")]
    [StringLength(30, MinimumLength = 1)]
    public string Source { get; set; } = "MANUAL";

    [Column("external_reference")]
    [StringLength(150)]
    public string? ExternalReference { get; set; }

    [Column("confirmed_by")]
    [StringLength(150)]
    public string? ConfirmedBy { get; set; }

    [Column("confirmed_at")]
    public DateTime? ConfirmedAt { get; set; }

    [Column("confirmation_notes")]
    [StringLength(1000)]
    public string? ConfirmationNotes { get; set; }

    [Column("cancelled_by_user_id")]
    public Guid? CancelledByUserId { get; set; }

    [Column("cancelled_at")]
    public DateTime? CancelledAt { get; set; }

    [Column("cancellation_reason")]
    [StringLength(1000)]
    public string? CancellationReason { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    [ForeignKey(nameof(DepartmentId))]
    public DepartmentEntity Department { get; set; } = null!;

    [ForeignKey(nameof(StatusId))]
    public TicketStatusEntity Status { get; set; } = null!;

    [ForeignKey(nameof(CategoryId))]
    public TicketCategoryEntity Category { get; set; } = null!;

    [ForeignKey(nameof(AssetId))]
    public AssetEntity? Asset { get; set; }

    [ForeignKey(nameof(CreatedByUserId))]
    public UserEntity CreatedByUser { get; set; } = null!;

    [ForeignKey(nameof(AssignedTechnicianId))]
    public UserEntity? AssignedTechnician { get; set; }

    [ForeignKey(nameof(CancelledByUserId))]
    public UserEntity? CancelledByUser { get; set; }
}
