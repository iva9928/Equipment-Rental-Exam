using EquipmentRental.Models;
using EquipmentRental.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentRental.Controllers;

[Authorize]
public class RentalController : Controller
{
    private readonly RentalService _service;
    private readonly EquipmentService _equipmentService;
    private readonly UserManager<ApplicationUser> _userManager;

    public RentalController(
        RentalService service,
        EquipmentService equipmentService,
        UserManager<ApplicationUser> userManager)
    {
        _service = service;
        _equipmentService = equipmentService;
        _userManager = userManager;
    }

    public async Task<IActionResult> Create(int? equipmentId)
    {
        var equipment = await _equipmentService.GetAllAsync(null);

        if (equipmentId != null)
        {
            equipment = equipment
                .Where(e => e.Id == equipmentId)
                .ToList();
        }

        ViewBag.Equipment = equipment;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        DateTime StartDate,
        DateTime EndDate,
        string Purpose,
        List<int> equipmentIds,
        List<int> quantities)
    {
        var user = await _userManager.GetUserAsync(User);

        if (equipmentIds == null || equipmentIds.Count == 0)
        {
            ModelState.AddModelError("", "Select at least one item.");
            return View();
        }

        var request = new RentalRequest
        {
            StartDate = StartDate,
            EndDate = EndDate,
            Purpose = Purpose,
            Status = "Pending",
            UserId = user.Id,
            Items = new List<RentalRequestItem>()
        };

        for (int i = 0; i < equipmentIds.Count; i++)
        {
            if (quantities[i] <= 0) continue;

            request.Items.Add(new RentalRequestItem
            {
                EquipmentItemId = equipmentIds[i],
                Quantity = quantities[i]
            });
        }

        await _service.CreateAsync(request);

        return RedirectToAction(nameof(MyRequests));
    }

    public async Task<IActionResult> MyRequests()
    {
        var user = await _userManager.GetUserAsync(User);
        var data = await _service.GetUserRequests(user.Id);

        return View(data);
    }
}