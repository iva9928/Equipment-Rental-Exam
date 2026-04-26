using EquipmentRental.Data;
using EquipmentRental.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.Services;

public class EquipmentService
{
    private readonly ApplicationDbContext _context;

    public EquipmentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<EquipmentItem>> GetAllAsync(string? search)
    {
        var query = _context.EquipmentItems.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x => x.Name.ToLower().Contains(search.ToLower()));
        }

        return await query.ToListAsync();
    }
}