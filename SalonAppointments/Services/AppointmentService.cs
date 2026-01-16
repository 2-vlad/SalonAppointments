using Microsoft.EntityFrameworkCore;
using SalonAppointments.Data;
using SalonAppointments.Models;

namespace SalonAppointments.Services;

public class AppointmentService : IAppointmentService
{
    private readonly ApplicationDbContext _context;

    public AppointmentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Appointment>> GetAllAsync()
    {
        return await _context.Appointments
            .Include(a => a.Client)
            .Include(a => a.Service)
            .OrderByDescending(a => a.StartTime)
            .ToListAsync();
    }

    public async Task<List<Appointment>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.Appointments
            .Include(a => a.Client)
            .Include(a => a.Service)
            .Where(a => a.StartTime >= startDate && a.StartTime <= endDate)
            .OrderBy(a => a.StartTime)
            .ToListAsync();
    }

    public async Task<List<Appointment>> GetByDateAsync(DateTime date)
    {
        var startOfDay = date.Date;
        var endOfDay = startOfDay.AddDays(1).AddTicks(-1);
        return await GetByDateRangeAsync(startOfDay, endOfDay);
    }

    public async Task<List<Appointment>> GetTodayAsync()
    {
        return await GetByDateAsync(DateTime.Today);
    }

    public async Task<List<Appointment>> GetUpcomingAsync(int days = 7)
    {
        var now = DateTime.UtcNow;
        var endDate = now.AddDays(days);
        return await _context.Appointments
            .Include(a => a.Client)
            .Include(a => a.Service)
            .Where(a => a.StartTime >= now && a.StartTime <= endDate && a.Status == AppointmentStatus.Scheduled)
            .OrderBy(a => a.StartTime)
            .ToListAsync();
    }

    public async Task<Appointment?> GetByIdAsync(int id)
    {
        return await _context.Appointments
            .Include(a => a.Client)
            .Include(a => a.Service)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Appointment> CreateAsync(Appointment appointment)
    {
        // Calculate end time based on service duration
        var service = await _context.Services.FindAsync(appointment.ServiceId);
        if (service == null)
            throw new ArgumentException("Serviciul selectat nu există");

        appointment.EndTime = appointment.StartTime.AddMinutes(service.DurationMinutes);
        appointment.CreatedAt = DateTime.UtcNow;
        appointment.Status = AppointmentStatus.Scheduled;

        // Check for conflicts
        if (!await IsTimeSlotAvailableAsync(appointment.StartTime, appointment.EndTime))
            throw new InvalidOperationException("Intervalul orar selectat nu este disponibil. Există deja o programare în acest interval.");

        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();
        return appointment;
    }

    public async Task<Appointment> UpdateAsync(Appointment appointment)
    {
        var existing = await _context.Appointments.FindAsync(appointment.Id);
        if (existing == null)
            throw new ArgumentException("Programarea nu a fost găsită");

        // Calculate end time based on service duration
        var service = await _context.Services.FindAsync(appointment.ServiceId);
        if (service == null)
            throw new ArgumentException("Serviciul selectat nu există");

        var newEndTime = appointment.StartTime.AddMinutes(service.DurationMinutes);

        // Check for conflicts (excluding current appointment)
        if (!await IsTimeSlotAvailableAsync(appointment.StartTime, newEndTime, appointment.Id))
            throw new InvalidOperationException("Intervalul orar selectat nu este disponibil. Există deja o programare în acest interval.");

        existing.ClientId = appointment.ClientId;
        existing.ServiceId = appointment.ServiceId;
        existing.StartTime = appointment.StartTime;
        existing.EndTime = newEndTime;
        existing.Notes = appointment.Notes;
        existing.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment == null)
            return false;

        _context.Appointments.Remove(appointment);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateStatusAsync(int id, AppointmentStatus status)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment == null)
            return false;

        appointment.Status = status;
        appointment.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsTimeSlotAvailableAsync(DateTime startTime, DateTime endTime, int? excludeAppointmentId = null)
    {
        var query = _context.Appointments
            .Where(a => a.Status != AppointmentStatus.Cancelled);

        if (excludeAppointmentId.HasValue)
            query = query.Where(a => a.Id != excludeAppointmentId.Value);

        // Check for overlapping appointments
        var hasConflict = await query.AnyAsync(a =>
            (startTime >= a.StartTime && startTime < a.EndTime) ||
            (endTime > a.StartTime && endTime <= a.EndTime) ||
            (startTime <= a.StartTime && endTime >= a.EndTime));

        return !hasConflict;
    }

    public async Task<List<Appointment>> GetByClientIdAsync(int clientId)
    {
        return await _context.Appointments
            .Include(a => a.Client)
            .Include(a => a.Service)
            .Where(a => a.ClientId == clientId)
            .OrderByDescending(a => a.StartTime)
            .ToListAsync();
    }
}

