using System.Net.Mail;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PostExpress.BLL.Common;
using PostExpress.BLL.Interfaces;
using PostExpress.BLL.Models;
using PostExpress.DAL;
using PostExpress.DAL.Models;

namespace PostExpress.BLL.Services;

public class UserService : IUserService
{
    private const int MinPasswordLength = 6;

    private readonly PostExpressDbContext _db;
    private readonly IPasswordHasher<User> _hasher;

    public UserService(PostExpressDbContext db, IPasswordHasher<User> hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    public Task<Result<UserDto>> RegisterAsync(RegisterRequest request)
        => CreateUserAsync(request, RoleNames.User);

    public async Task<Result<UserDto>> CreateUserAsync(RegisterRequest request, string roleName)
    {
        var firstName = request.FirstName?.Trim() ?? string.Empty;
        var lastName = request.LastName?.Trim() ?? string.Empty;
        var email = request.Email?.Trim().ToLowerInvariant() ?? string.Empty;
        var password = request.Password ?? string.Empty;

        if (firstName.Length == 0 || lastName.Length == 0)
            return Result.Fail<UserDto>("Ime i prezime su obavezni.");

        if (!MailAddress.TryCreate(email, out _))
            return Result.Fail<UserDto>("Email adresa nije ispravna.");

        if (password.Length < MinPasswordLength)
            return Result.Fail<UserDto>($"Lozinka mora imati najmanje {MinPasswordLength} karaktera.");

        if (await _db.Users.AnyAsync(u => u.Email == email))
            return Result.Fail<UserDto>("Nalog sa ovom email adresom već postoji.");

        var role = await _db.Roles.FirstOrDefaultAsync(r => r.Name == roleName);
        if (role == null)
            return Result.Fail<UserDto>("Tražena uloga ne postoji.");

        var user = new User
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            RoleId = role.Id,
            IsActive = true
        };
        user.PasswordHash = _hasher.HashPassword(user, password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return Result.Ok(ToDto(user, role.Name));
    }

    public async Task<Result<UserDto>> AuthenticateAsync(string email, string password)
    {
        const string invalid = "Pogrešan email ili lozinka.";

        var normalized = email?.Trim().ToLowerInvariant() ?? string.Empty;
        var user = await _db.Users.Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == normalized);

        if (user == null || !user.IsActive)
            return Result.Fail<UserDto>(invalid);

        var check = _hasher.VerifyHashedPassword(user, user.PasswordHash, password ?? string.Empty);
        if (check == PasswordVerificationResult.Failed)
            return Result.Fail<UserDto>(invalid);

        return Result.Ok(ToDto(user, user.Role.Name));
    }

    public async Task<List<UserDto>> GetAllAsync()
    {
        var users = await _db.Users.Include(u => u.Role).AsNoTracking()
            .OrderBy(u => u.LastName).ThenBy(u => u.FirstName).ToListAsync();
        return users.Select(u => ToDto(u, u.Role.Name)).ToList();
    }

    public async Task<List<UserDto>> GetCouriersAsync()
    {
        var users = await _db.Users.Include(u => u.Role).AsNoTracking()
            .Where(u => u.Role.Name == RoleNames.Courier && u.IsActive)
            .OrderBy(u => u.LastName).ThenBy(u => u.FirstName).ToListAsync();
        return users.Select(u => ToDto(u, u.Role.Name)).ToList();
    }

    public async Task<Result> SetActiveAsync(int userId, bool isActive, int actingUserId)
    {
        if (userId == actingUserId)
            return Result.Fail("Ne možete deaktivirati sopstveni nalog.");

        var user = await _db.Users.FindAsync(userId);
        if (user == null)
            return Result.Fail("Korisnik nije pronađen.");

        user.IsActive = isActive;
        await _db.SaveChangesAsync();
        return Result.Ok();
    }

    private static UserDto ToDto(User u, string roleName) => new()
    {
        Id = u.Id,
        FirstName = u.FirstName,
        LastName = u.LastName,
        Email = u.Email,
        Role = roleName,
        IsActive = u.IsActive
    };
}
