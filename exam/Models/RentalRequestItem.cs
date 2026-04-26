using System.ComponentModel.DataAnnotations;

namespace exam.Models;

/// <summary>
/// Junction entity between RentalRequest and Equipment.
/// Contains the request id, equipment id and the requested quantity.
/// Implemented with its own primary key to keep EF Core configuration simple.
/// </summary>
public class RentalRequestItem
{
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// FK to RentalRequest.
    /// </summary>
    [Required]
    public int RentalRequestId { get; set; }
    public RentalRequest? RentalRequest { get; set; }

    /// <summary>
    /// FK to Equipment.
    /// </summary>
    [Required]
    public int EquipmentId { get; set; }
    public Equipment? Equipment { get; set; }

    /// <summary>
    /// Requested quantity (must be at least 1).
    /// </summary>
    [Required]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}