using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalonAppointments.Models;

public class Service
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Numele serviciului este obligatoriu")]
    [StringLength(100, ErrorMessage = "Numele nu poate depăși 100 de caractere")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Durata este obligatorie")]
    [Range(5, 480, ErrorMessage = "Durata trebuie să fie între 5 și 480 minute")]
    public int DurationMinutes { get; set; }

    [Required(ErrorMessage = "Prețul este obligatoriu")]
    [Column(TypeName = "decimal(10,2)")]
    [Range(0, 100000, ErrorMessage = "Prețul trebuie să fie între 0 și 100.000")]
    public decimal Price { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

