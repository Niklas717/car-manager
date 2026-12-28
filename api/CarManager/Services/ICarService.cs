using CarManager.Dtos;

namespace CarManager.Services;

public interface ICarService
{
    Task<ServiceResult<List<CarDto>>> GetCarsAsync();
    Task<ServiceResult<CarDto>> GetCarAsync(int id);
    Task<ServiceResult<CarDto>> CreateCarAsync(SaveCarDto dto);
    Task<ServiceResult> UpdateCarAsync(int id, SaveCarDto dto);
    Task<ServiceResult> DeleteCarAsync(int id);
}
