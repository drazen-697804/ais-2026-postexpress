using PostExpress.BLL.Common;
using PostExpress.BLL.Models;

namespace PostExpress.BLL.Interfaces;

public interface ICityService
{
    Task<List<CityDto>> GetAllAsync();
    Task<CityDto?> GetByIdAsync(int id);
    Task<Result<CityDto>> CreateAsync(CityDto city);
    Task<Result> UpdateAsync(CityDto city);
    Task<Result> DeleteAsync(int id);
}
