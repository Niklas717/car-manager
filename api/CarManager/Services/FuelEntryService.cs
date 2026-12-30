using System.Linq.Expressions;
using CarManager.Dtos;
using CarManager.Models;
using Microsoft.EntityFrameworkCore;

namespace CarManager.Services;

public class FuelEntryService(CarManagerContext context) : IFuelEntryService
{
    private static readonly Expression<Func<Tankfuellung, FuelEntryDto>> ToDto = e => new FuelEntryDto(
        e.Id,
        e.FahrzeugId,
        e.KraftstoffartId,
        e.Kraftstoffart.Name,
        e.Datum,
        e.Kilometerstand,
        e.Liter,
        e.Preis);

    public async Task<ServiceResult<List<FuelEntryDto>>> GetFuelEntriesAsync(int? carId)
    {
        if (carId is not null && !await CarExistsAsync(carId.Value))
            return ServiceResult<List<FuelEntryDto>>.NotFound("Car not found.");

        var entries = await context.Tankfuellungs
            .Where(e => carId == null || e.FahrzeugId == carId)
            .OrderByDescending(e => e.Datum)
            .ThenByDescending(e => e.Id)
            .Select(ToDto)
            .ToListAsync();

        return ServiceResult<List<FuelEntryDto>>.Ok(entries);
    }

    public async Task<ServiceResult<FuelEntryDto>> GetFuelEntryAsync(int id)
    {
        var entry = await context.Tankfuellungs
            .Where(e => e.Id == id)
            .Select(ToDto)
            .FirstOrDefaultAsync();

        return entry is null
            ? ServiceResult<FuelEntryDto>.NotFound("Fuel entry not found.")
            : ServiceResult<FuelEntryDto>.Ok(entry);
    }

    public async Task<ServiceResult<FuelEntryDto>> CreateFuelEntryAsync(SaveFuelEntryDto dto)
    {
        if (!IsValidDate(dto.Date))
            return ServiceResult<FuelEntryDto>.Invalid("The date must be between 1886 and today.");

        if (!await ReferencesExistAsync(dto))
            return ServiceResult<FuelEntryDto>.Invalid("Unknown car or fuel type.");

        var entry = new Tankfuellung();
        Apply(dto, entry);
        context.Tankfuellungs.Add(entry);
        await context.SaveChangesAsync();

        return await GetFuelEntryAsync(entry.Id);
    }

    public async Task<ServiceResult> UpdateFuelEntryAsync(int id, SaveFuelEntryDto dto)
    {
        var entry = await context.Tankfuellungs.FindAsync(id);
        if (entry is null)
            return ServiceResult.NotFound("Fuel entry not found.");

        if (!IsValidDate(dto.Date))
            return ServiceResult.Invalid("The date must be between 1886 and today.");

        if (!await ReferencesExistAsync(dto))
            return ServiceResult.Invalid("Unknown car or fuel type.");

        Apply(dto, entry);
        await context.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteFuelEntryAsync(int id)
    {
        var entry = await context.Tankfuellungs.FindAsync(id);
        if (entry is null)
            return ServiceResult.NotFound("Fuel entry not found.");

        context.Tankfuellungs.Remove(entry);
        await context.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    private static bool IsValidDate(DateTime date)
    {
        // 1886: year of the first car
        return date.Year >= 1886 && date.Date <= DateTime.Today;
    }

    private Task<bool> CarExistsAsync(int carId)
    {
        return context.Fahrzeugs.AnyAsync(f => f.Id == carId);
    }

    private async Task<bool> ReferencesExistAsync(SaveFuelEntryDto dto)
    {
        return await CarExistsAsync(dto.CarId)
            && await context.Kraftstoffarts.AnyAsync(k => k.Id == dto.FuelTypeId);
    }

    private static void Apply(SaveFuelEntryDto dto, Tankfuellung entry)
    {
        entry.FahrzeugId = dto.CarId;
        entry.KraftstoffartId = dto.FuelTypeId;
        entry.Datum = dto.Date;
        entry.Kilometerstand = dto.Mileage;
        entry.Liter = dto.Liters;
        entry.Preis = dto.Price;
    }
}
