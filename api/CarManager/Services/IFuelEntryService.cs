using CarManager.Dtos;

namespace CarManager.Services;

public interface IFuelEntryService
{
    Task<ServiceResult<List<FuelEntryDto>>> GetFuelEntriesAsync(int? carId);
    Task<ServiceResult<FuelEntryDto>> GetFuelEntryAsync(int id);
    Task<ServiceResult<FuelEntryDto>> CreateFuelEntryAsync(SaveFuelEntryDto dto);
    Task<ServiceResult> UpdateFuelEntryAsync(int id, SaveFuelEntryDto dto);
    Task<ServiceResult> DeleteFuelEntryAsync(int id);
}
