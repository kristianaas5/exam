using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace exam.Models;
/// <summary>
/// Application user entity that extends <see cref="IdentityUser"/>.
/// Stores profile data (first/last name), a national identifier (EGN),
/// a soft-delete flag and navigation to the user's reservations.
/// </summary>
public class User : IdentityUser
{
    /// <summary>
    /// User first name. Required. Maximum length 50 characters.
    /// </summary>
    [Required]
    [StringLength(50)]
    public required string FirstName { get; set; }

    /// <summary>
    /// User last name. Required. Maximum length 50 characters.
    /// </summary>
    [Required]
    [StringLength(50)]
    public required string LastName { get; set; }

    /// <summary>
    /// Navigation property for rental requests created by the user.
    /// Initialized to an empty collection to avoid null checks.
    /// </summary>
    public ICollection<RentalRequest> RentalRequests { get; set; } = new List<RentalRequest>();
}
