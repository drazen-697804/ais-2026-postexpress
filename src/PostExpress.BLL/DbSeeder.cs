using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PostExpress.BLL.Common;
using PostExpress.BLL.Interfaces;
using PostExpress.BLL.Models;
using PostExpress.DAL;

namespace PostExpress.BLL;

public static class DbSeeder
{
    /// <summary>
    /// Primenjuje migracije i, ako je baza prazna, pravi tri probna naloga (po jedan za svaku ulogu).
    /// </summary>
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PostExpressDbContext>();
        var users = scope.ServiceProvider.GetRequiredService<IUserService>();

        await db.Database.MigrateAsync();

        if (await db.Users.AnyAsync())
            return;

        await users.CreateUserAsync(new RegisterRequest
        {
            FirstName = "Admin", LastName = "PostExpress",
            Email = "admin@postexpress.rs", Password = "Admin123!"
        }, RoleNames.Admin);

        await users.CreateUserAsync(new RegisterRequest
        {
            FirstName = "Marko", LastName = "Kurir",
            Email = "kurir@postexpress.rs", Password = "Kurir123!"
        }, RoleNames.Courier);

        await users.CreateUserAsync(new RegisterRequest
        {
            FirstName = "Ana", LastName = "Korisnik",
            Email = "korisnik@postexpress.rs", Password = "Korisnik123!"
        }, RoleNames.User);
    }
}
