using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace SalonAppointments.Models;

public class ApplicationUser : IdentityUser
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    // Navigation property for user's appointments
    public List<Appointment> Appointments { get; set; } = new();
}

// Static class for role names
public static class UserRoles
{
    public const string Administrator = "Administrator";
    public const string User = "User";
}

