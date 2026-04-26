using System.ComponentModel.DataAnnotations;

namespace exam.Models;

/// <summary>
/// Status for a rental request. Default on create is Pending ("В изчакване").
/// </summary>
public enum RentalRequestStatus
{
    Pending,
    Approved,
    Rejected,
    Cancelled
}

/// <summary>
/// Rental request created by a user. Contains date range, comment, status and items.
/// </summary>
public class RentalRequest
{
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Start date of the requested period.
    /// </summary>
    [Required]
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; }

    /// <summary>
    /// End date of the requested period.
    /// </summary>
    [Required]
    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; }

    /// <summary>
    /// Comment / purpose of use.
    /// </summary>
    [StringLength(1000)]
    public string? Comment { get; set; }

    /// <summary>
    /// Request status. Defaults to Pending on creation.
    /// </summary>
    [Required]
    public RentalRequestStatus Status { get; set; } = RentalRequestStatus.Pending;

    /// <summary>
    /// FK to the user who created the request (IdentityUser key is string).
    /// </summary>
    [Required]
    public string UserId { get; set; } = null!;

    public User? User { get; set; }

    /// <summary>
    /// Junction collection — one request contains one or more equipment items.
    /// </summary>
    public ICollection<RentalRequestItem> Items { get; set; } = new List<RentalRequestItem>();
}