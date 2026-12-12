using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace PostExpress.MVC.Controllers;

/// <summary>Zajednicka osnova: podaci o prijavljenom korisniku iz cookie-ja.</summary>
public abstract class BaseController : Controller
{
    protected int CurrentUserId =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

    protected string CurrentRole =>
        User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
}
