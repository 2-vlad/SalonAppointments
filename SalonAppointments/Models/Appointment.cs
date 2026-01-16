using System.ComponentModel.DataAnnotations;

namespace SalonAppointments.Models;

public class Appointment
{
    public int Id { get; set; }

    [Required]
    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;

    [Required]
    public int ServiceId { get; set; }
    public Service Service { get; set; } = null!;

    [Required(ErrorMessage = "Data și ora sunt obligatorii")]
    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;

    [StringLength(500)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // User who created/owns this appointment
    public string? CreatedByUserId { get; set; }
    public ApplicationUser? CreatedByUser { get; set; }
}

public enum AppointmentStatus
{
    Scheduled = 0,   // Programat
    Completed = 1,   // Finalizat
    Cancelled = 2,   // Anulat
    NoShow = 3       // Nu s-a prezentat
}
