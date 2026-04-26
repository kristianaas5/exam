using System.ComponentModel.DataAnnotations;

namespace exam.Models;

/// <summary>
/// Equipment entity representing an item that can be reserved or tracked.
/// </summary>
public enum EquipmentCondition
{
    New,
    Used,
    ForRepair,
    Other
}

public class Equipment
{
    /// <summary>
    /// Primary key.
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Name — text up to 64 characters.
    /// </summary>
    [Required]
    [StringLength(64)]
    public required string Name { get; set; }

    /// <summary>
    /// Short description — text up to 255 characters. Optional.
    /// </summary>
    [StringLength(255)]
    public string? ShortDescription { get; set; }

    /// <summary>
    /// Available quantity (non-negative).
    /// </summary>
    [Required]
    [Range(0, int.MaxValue)]
    public int AvailableQuantity { get; set; }

    /// <summary>
    /// Photo URL (optional).
    /// </summary>
    [Url]
    [StringLength(2048)]
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Condition, e.g. "New", "Used", "ForRepair".
    /// </summary>
    [Required]
    public EquipmentCondition Condition { get; set; } = EquipmentCondition.New;
}
