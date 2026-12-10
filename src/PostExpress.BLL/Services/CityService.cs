using Microsoft.EntityFrameworkCore;
using PostExpress.BLL.Common;
using PostExpress.BLL.Interfaces;
using PostExpress.BLL.Models;
using PostExpress.DAL;
using PostExpress.DAL.Models;

namespace PostExpress.BLL.Services;

public class CityService : ICityService
{
    private readonly PostExpressDbContext _db;

    public CityService(PostExpressDbContext db) => _db = db;

    public async Task<List<CityDto>> GetAllAsync()
    {
        var cities = await _db.Cities.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        return cities.Select(ToDto).ToList();
    }

    public async Task<CityDto?> GetByIdAsync(int id)
    {
        var city = await _db.Cities.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        return city == null ? null : ToDto(city);
    }

    public async Task<Result<CityDto>> CreateAsync(CityDto dto)
    {
        var error = Validate(dto);
        if (error != null) return Result.Fail<CityDto>(error);

        var name = dto.Name.Trim();
        if (await _db.Cities.AnyAsync(c => c.Name == name))
            return Result.Fail<CityDto>("Grad sa tim nazivom već postoji.");

        var city = new City { Name = name, PostalCode = dto.PostalCode.Trim(), Zone = dto.Zone };
        _db.Cities.Add(city);
        await _db.SaveChangesAsync();
        return Result.Ok(ToDto(city));
    }

    public async Task<Result> UpdateAsync(CityDto dto)
    {
        var error = Validate(dto);
        if (error != null) return Result.Fail(error);

        var city = await _db.Cities.FindAsync(dto.Id);
        if (city == null) return Result.Fail("Grad nije pronađen.");

        var name = dto.Name.Trim();
        if (await _db.Cities.AnyAsync(c => c.Name == name && c.Id != dto.Id))
            return Result.Fail("Grad sa tim nazivom već postoji.");

        city.Name = name;
        city.PostalCode = dto.PostalCode.Trim();
        city.Zone = dto.Zone;
        await _db.SaveChangesAsync();
        return Result.Ok();
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var city = await _db.Cities.FindAsync(id);
        if (city == null) return Result.Fail("Grad nije pronađen.");

        if (await _db.Shipments.AnyAsync(s => s.CityId == id))
            return Result.Fail("Grad se ne može obrisati jer postoje pošiljke za taj grad.");

        _db.Cities.Remove(city);
        await _db.SaveChangesAsync();
        return Result.Ok();
    }

    private static string? Validate(CityDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name)) return "Naziv grada je obavezan.";
        if (string.IsNullOrWhiteSpace(dto.PostalCode)) return "Poštanski broj je obavezan.";
        if (dto.Zone < 1 || dto.Zone > 3) return "Zona mora biti 1, 2 ili 3.";
        return null;
    }

    private static CityDto ToDto(City c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        PostalCode = c.PostalCode,
        Zone = c.Zone
    };
}
