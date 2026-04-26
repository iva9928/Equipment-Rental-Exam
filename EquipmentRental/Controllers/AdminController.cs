using EquipmentRental.Data;
using EquipmentRental.Models;
using EquipmentRental.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentRental.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly RentalService _service;
    private readonly ApplicationDbContext _context;

    public AdminController(RentalService service, ApplicationDbContext context)
    {
        _service = service;
        _context = context;
    }

    public IActionResult Dashboard()
    {
        var model = new
        {
            Users = _context.Users.Count(),
            Equipment = _context.EquipmentItems.Count(),
            Requests = _context.RentalRequests.Count(),
            Pending = _context.RentalRequests.Count(x => x.Status == "Pending")
        };

        return View(model);
    }

    public async Task<IActionResult> AllRequests()
    {
        var data = await _service.GetAllAsync();
        return View(data);
    }

    public async Task<IActionResult> Approve(int id)
    {
        await _service.ChangeStatus(id, "Approved");
        return RedirectToAction(nameof(AllRequests));
    }

    public async Task<IActionResult> Reject(int id)
    {
        await _service.ChangeStatus(id, "Rejected");
        return RedirectToAction(nameof(AllRequests));
    }
    public IActionResult Users()
    {
        var users = _context.Users.ToList();
        return View(users);
    }

    public async Task<IActionResult> DeleteUser(string id)
    {
        var user = await _context.Users.FindAsync(id);

        if (user != null)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Users));
    }
}