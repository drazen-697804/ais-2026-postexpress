using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PostExpress.BLL.Common;
using PostExpress.BLL.Interfaces;
using PostExpress.BLL.Models;
using PostExpress.DAL.Models;
using PostExpress.MVC.Helpers;
using PostExpress.MVC.ViewModels;

namespace PostExpress.MVC.Controllers;

[Authorize]
public class ShipmentController : BaseController
{
    private readonly IShipmentService _shipments;
    private readonly ICityService _cities;
    private readonly IUserService _users;

    public ShipmentController(IShipmentService shipments, ICityService cities, IUserService users)
    {
        _shipments = shipments;
        _cities = cities;
        _users = users;
    }

    // Lista: admin vidi sve, kurir dodeljene, korisnik svoje (pravilo je u BLL-u)
    public async Task<IActionResult> Index(ShipmentStatus? status, string? search)
    {
        var items = await _shipments.GetListAsync(CurrentUserId, CurrentRole, status, search);
        return View(new ShipmentListViewModel { Items = items, Status = status, Search = search });
    }

    [HttpGet, Authorize(Roles = RoleNames.User)]
    public async Task<IActionResult> Create()
    {
        var model = new CreateShipmentViewModel();
        await FillCitiesAsync(model);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = RoleNames.User)]
    public async Task<IActionResult> Create(CreateShipmentViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await FillCitiesAsync(model);
            return View(model);
        }

        var result = await _shipments.CreateAsync(CurrentUserId, new CreateShipmentRequest
        {
            RecipientName = model.RecipientName,
            RecipientPhone = model.RecipientPhone,
            RecipientAddress = model.RecipientAddress,
            CityId = model.CityId,
            WeightKg = model.WeightKg ?? 0
        });

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error);
            await FillCitiesAsync(model);
            return View(model);
        }

        TempData["Success"] = $"Pošiljka je kreirana. Broj za praćenje: {result.Value!.TrackingNumber}";
        return RedirectToAction(nameof(Details), new { id = result.Value.Id });
    }

    // Poziva se iz JavaScript-a na formi za prikaz cene pre slanja
    [HttpGet, Authorize(Roles = RoleNames.User)]
    public async Task<IActionResult> CalculatePrice(decimal weightKg, int cityId)
    {
        var result = await _shipments.CalculatePriceAsync(weightKg, cityId);
        return Json(new
        {
            success = result.Success,
            price = result.Success ? Fmt.Money(result.Value) : null,
            error = result.Error
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        var result = await _shipments.GetByIdAsync(id, CurrentUserId, CurrentRole);
        if (!result.Success)
            return NotFound();

        var shipment = result.Value!;
        var model = new ShipmentDetailsViewModel
        {
            Shipment = shipment,
            AllowedStatuses = _shipments.GetAllowedNextStatuses(shipment, CurrentRole).ToList()
        };

        if (CurrentRole == RoleNames.Admin)
        {
            model.CanAssignCourier = shipment.Status is ShipmentStatus.Created
                                                      or ShipmentStatus.PickedUp
                                                      or ShipmentStatus.DeliveryFailed;
            if (model.CanAssignCourier)
                model.Couriers = await _users.GetCouriersAsync();
        }

        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, ShipmentStatus newStatus, string? note)
    {
        var result = await _shipments.ChangeStatusAsync(id, newStatus, CurrentUserId, CurrentRole, note);

        if (result.Success)
            TempData["Success"] = "Status pošiljke je ažuriran.";
        else
            TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> AssignCourier(int id, int courierId)
    {
        var result = await _shipments.AssignCourierAsync(id, courierId);

        if (result.Success)
            TempData["Success"] = "Kurir je dodeljen pošiljci.";
        else
            TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task FillCitiesAsync(CreateShipmentViewModel model)
    {
        var cities = await _cities.GetAllAsync();
        model.Cities = cities
            .Select(c => new SelectListItem(c.Name + " (zona " + c.Zone + ")", c.Id.ToString()))
            .ToList();
    }
}
