using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PostExpress.BLL.Interfaces;
using PostExpress.MVC.ViewModels;

namespace PostExpress.MVC.Controllers;

/// <summary>Javno pracenje posiljke po broju - ne zahteva prijavu.</summary>
[AllowAnonymous]
public class TrackingController : Controller
{
    private readonly IShipmentService _shipments;

    public TrackingController(IShipmentService shipments) => _shipments = shipments;

    public async Task<IActionResult> Index(string? number)
    {
        var model = new TrackingViewModel { Number = number };

        if (!string.IsNullOrWhiteSpace(number))
        {
            model.Searched = true;
            model.Shipment = await _shipments.TrackAsync(number);
        }

        return View(model);
    }
}
