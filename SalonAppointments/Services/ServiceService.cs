using Microsoft.EntityFrameworkCore;
using SalonAppointments.Data;
using SalonAppointments.Models;

namespace SalonAppointments.Services;

public class ServiceService : IServiceService
{
    private readonly ApplicationDbContext _context;

    public ServiceService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Service>> GetAllAsync()
    {
        return await _context.Services
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<List<Service>> GetActiveAsync()
    {
        return await _context.Services
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<Service?> GetByIdAsync(int id)
    {
        return await _context.Services.FindAsync(id);
    }

    public async Task<Service> CreateAsync(Service service)
    {
        service.CreatedAt = DateTime.UtcNow;
        _context.Services.Add(service);
        await _context.SaveChangesAsync();
        return service;
    }

    public async Task<Service> UpdateAsync(Service service)
    {
        var existing = await _context.Services.FindAsync(service.Id);
        if (existing == null)
            throw new ArgumentException("Serviciul nu a fost găsit");

        existing.Name = service.Name;
        existing.Description = service.Description;
        existing.DurationMinutes = service.DurationMinutes;
        existing.Price = service.Price;
        existing.IsActive = service.IsActive;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var service = await _context.Services.FindAsync(id);
        if (service == null)
            return false;

        // Check if service has appointments
        var hasAppointments = await _context.Appointments.AnyAsync(a => a.ServiceId == id);
        if (hasAppointments)
            throw new InvalidOperationException("Nu se poate șterge serviciul deoarece are programări asociate. Puteți să-l dezactivați în schimb.");

        _context.Services.Remove(service);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ToggleActiveAsync(int id)
    {
        var service = await _context.Services.FindAsync(id);
        if (service == null)
            return false;

        service.IsActive = !service.IsActive;
        await _context.SaveChangesAsync();
        return true;
    }
}

