using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using PostExpress.BLL.Interfaces;
using PostExpress.BLL.Services;
using PostExpress.DAL.Models;

namespace PostExpress.BLL;

public static class DependencyInjection
{
    /// <summary>Registruje sve servise BLL-a. Poziva se iz Program.cs u MVC projektu.</summary>
    public static IServiceCollection AddBusinessLogic(this IServiceCollection services)
    {
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ICityService, CityService>();
        services.AddScoped<IShipmentService, ShipmentService>();
        return services;
    }
}
