using EquipmentRental.Data;
using EquipmentRental.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.Services;

public class RentalService
{
    private readonly ApplicationDbContext _context;

    public RentalService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task CreateAsync(RentalRequest request)
    {
        _context.RentalRequests.Add(request);
        await _context.SaveChangesAsync();
    }

    public async Task<List<RentalRequest>> GetUserRequests(string userId)
    {
        return await _context.RentalRequests
            .Include(r => r.Items)
                .ThenInclude(i => i.EquipmentItem)
            .Where(r => r.UserId == userId)
            .ToListAsync();
    }

    public async Task<List<RentalRequest>> GetAllAsync()
    {
        return await _context.RentalRequests
            .Include(r => r.User) 
            .Include(r => r.Items)
                .ThenInclude(i => i.EquipmentItem)
            .ToListAsync();
    }

    public async Task ChangeStatus(int id, string status)
    {
        var request = await _context.RentalRequests.FindAsync(id);

        if (request == null)
            return;

        request.Status = status;

        await _context.SaveChangesAsync();
    }
}