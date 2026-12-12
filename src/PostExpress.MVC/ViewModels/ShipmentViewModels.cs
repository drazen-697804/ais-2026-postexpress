using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using PostExpress.BLL.Models;
using PostExpress.DAL.Models;

namespace PostExpress.MVC.ViewModels;

public class CreateShipmentViewModel
{
    [Required(ErrorMessage = "Ime primaoca je obavezno.")]
    [StringLength(150)]
    [Display(Name = "Ime i prezime primaoca")]
    public string RecipientName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon primaoca je obavezan.")]
    [StringLength(30)]
    [Display(Name = "Telefon primaoca")]
    public string RecipientPhone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Adresa primaoca je obavezna.")]
    [StringLength(250)]
    [Display(Name = "Adresa primaoca")]
    public string RecipientAddress { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Izaberite grad.")]
    [Display(Name = "Grad")]
    public int CityId { get; set; }

    [Required(ErrorMessage = "Težina je obavezna.")]
    [Range(typeof(decimal), "0.1", "30", ErrorMessage = "Težina mora biti između 0,1 i 30 kg.")]
    [Display(Name = "Težina (kg)")]
    public decimal? WeightKg { get; set; }

    public List<SelectListItem> Cities { get; set; } = new();
}

public class ShipmentListViewModel
{
    public List<ShipmentDto> Items { get; set; } = new();
    public ShipmentStatus? Status { get; set; }
    public string? Search { get; set; }
}

public class ShipmentDetailsViewModel
{
    public ShipmentDto Shipment { get; set; } = null!;
    public List<ShipmentStatus> AllowedStatuses { get; set; } = new();
    public bool CanAssignCourier { get; set; }
    public List<UserDto> Couriers { get; set; } = new();
}

public class TrackingViewModel
{
    public string? Number { get; set; }
    public bool Searched { get; set; }
    public ShipmentDto? Shipment { get; set; }
}
