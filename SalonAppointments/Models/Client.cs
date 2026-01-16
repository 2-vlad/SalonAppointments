using System.ComponentModel.DataAnnotations;

namespace SalonAppointments.Models;

public class Client
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Numele este obligatoriu")]
    [StringLength(100, ErrorMessage = "Numele nu poate depăși 100 de caractere")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefonul este obligatoriu")]
    [Phone(ErrorMessage = "Număr de telefon invalid")]
    [StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Adresă de email invalidă")]
    [StringLength(100)]
    public string? Email { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property
    public List<Appointment> Appointments { get; set; } = new();
}

