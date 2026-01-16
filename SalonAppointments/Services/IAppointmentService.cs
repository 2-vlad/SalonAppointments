using SalonAppointments.Models;

namespace SalonAppointments.Services;

public interface IAppointmentService
{
    Task<List<Appointment>> GetAllAsync();
    Task<List<Appointment>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<List<Appointment>> GetByDateAsync(DateTime date);
    Task<List<Appointment>> GetTodayAsync();
    Task<List<Appointment>> GetUpcomingAsync(int days = 7);
    Task<Appointment?> GetByIdAsync(int id);
    Task<Appointment> CreateAsync(Appointment appointment);
    Task<Appointment> UpdateAsync(Appointment appointment);
    Task<bool> DeleteAsync(int id);
    Task<bool> UpdateStatusAsync(int id, AppointmentStatus status);
    Task<bool> IsTimeSlotAvailableAsync(DateTime startTime, DateTime endTime, int? excludeAppointmentId = null);
    Task<List<Appointment>> GetByClientIdAsync(int clientId);
}

