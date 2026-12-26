
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalTickets.Api.Entities;

[Table("assets")]
public class AssetEntity
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Column("asset_type_id")]
    public Guid AssetTypeId { get; set; }

    [Column("department_id")]
    public Guid DepartmentId { get; set; }

    [Column("asset_code")]
    [StringLength(50)]
    public string? AssetCode { get; set; }

    [Required]
    [Column("name")]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Column("description")]
    [StringLength(500)]
    public string? Description { get; set; }

    [Column("brand")]
    [StringLength(100)]
    public string? Brand { get; set; }

    [Column("model")]
    [StringLength(100)]
    public string? Model { get; set; }

    [Column("serial_number")]
    [StringLength(150)]
    public string? SerialNumber { get; set; }

    [Column("location")]
    [StringLength(200)]
    public string? Location { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; } = true;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    [ForeignKey(nameof(AssetTypeId))]
    public AssetTypeEntity AssetType { get; set; } = null!;

    [ForeignKey(nameof(DepartmentId))]
    public DepartmentEntity Department { get; set; } = null!;
}
