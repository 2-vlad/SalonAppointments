using SalonAppointments.Models;

namespace SalonAppointments.Services;

public interface IServiceService
{
    Task<List<Service>> GetAllAsync();
    Task<List<Service>> GetActiveAsync();
    Task<Service?> GetByIdAsync(int id);
    Task<Service> CreateAsync(Service service);
    Task<Service> UpdateAsync(Service service);
    Task<bool> DeleteAsync(int id);
    Task<bool> ToggleActiveAsync(int id);
}

