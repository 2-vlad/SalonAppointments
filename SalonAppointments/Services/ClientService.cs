using Microsoft.EntityFrameworkCore;
using SalonAppointments.Data;
using SalonAppointments.Models;

namespace SalonAppointments.Services;

public class ClientService : IClientService
{
    private readonly ApplicationDbContext _context;

    public ClientService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Client>> GetAllAsync()
    {
        return await _context.Clients
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<Client?> GetByIdAsync(int id)
    {
        return await _context.Clients
            .Include(c => c.Appointments)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Client> CreateAsync(Client client)
    {
        client.CreatedAt = DateTime.UtcNow;
        _context.Clients.Add(client);
        await _context.SaveChangesAsync();
        return client;
    }

    public async Task<Client> UpdateAsync(Client client)
    {
        var existing = await _context.Clients.FindAsync(client.Id);
        if (existing == null)
            throw new ArgumentException("Clientul nu a fost găsit");

        existing.Name = client.Name;
        existing.Phone = client.Phone;
        existing.Email = client.Email;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var client = await _context.Clients.FindAsync(id);
        if (client == null)
            return false;

        // Check if client has appointments
        var hasAppointments = await _context.Appointments.AnyAsync(a => a.ClientId == id);
        if (hasAppointments)
            throw new InvalidOperationException("Nu se poate șterge clientul deoarece are programări asociate");

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Client>> SearchAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetAllAsync();

        var term = searchTerm.ToLower();
        return await _context.Clients
            .Where(c => c.Name.ToLower().Contains(term) || 
                       c.Phone.Contains(term) || 
                       (c.Email != null && c.Email.ToLower().Contains(term)))
            .OrderBy(c => c.Name)
            .ToListAsync();
    }
}

