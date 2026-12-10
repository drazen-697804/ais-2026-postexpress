using PostExpress.BLL.Common;
using PostExpress.BLL.Models;

namespace PostExpress.BLL.Interfaces;

public interface IUserService
{
    /// <summary>Javna registracija - uvek pravi korisnika sa ulogom User.</summary>
    Task<Result<UserDto>> RegisterAsync(RegisterRequest request);

    /// <summary>Pravljenje naloga sa zadatom ulogom (koristi admin i seeder).</summary>
    Task<Result<UserDto>> CreateUserAsync(RegisterRequest request, string roleName);

    Task<Result<UserDto>> AuthenticateAsync(string email, string password);
    Task<List<UserDto>> GetAllAsync();
    Task<List<UserDto>> GetCouriersAsync();
    Task<Result> SetActiveAsync(int userId, bool isActive, int actingUserId);
}
