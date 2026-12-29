using System.Linq.Expressions;
using CarManager.Dtos;
using CarManager.Models;
using Microsoft.EntityFrameworkCore;

namespace CarManager.Services;

public class CarService(CarManagerContext context) : ICarService
{
    private static readonly Expression<Func<Fahrzeug, CarDto>> ToDto = f => new CarDto(
        f.Id,
        f.Fahrgestellnummer,
        f.Modell.Hersteller.Name,
        f.Modell.Name,
        f.Halter.Name,
        f.Kennzeichen,
        f.Erstzulassung);

    public async Task<ServiceResult<List<CarDto>>> GetCarsAsync()
    {
        var cars = await context.Fahrzeugs.Select(ToDto).ToListAsync();
        return ServiceResult<List<CarDto>>.Ok(cars);
    }

    public async Task<ServiceResult<CarDto>> GetCarAsync(int id)
    {
        var car = await context.Fahrzeugs
            .Where(f => f.Id == id)
            .Select(ToDto)
            .FirstOrDefaultAsync();

        return car is null
            ? ServiceResult<CarDto>.NotFound("Car not found.")
            : ServiceResult<CarDto>.Ok(car);
    }

    public async Task<ServiceResult<CarDto>> CreateCarAsync(SaveCarDto dto)
    {
        if (!IsValidRegistrationDate(dto.FirstRegistration))
            return ServiceResult<CarDto>.Invalid("The first registration date is not valid.");

        if (!await ReferencesExistAsync(dto))
            return ServiceResult<CarDto>.Invalid("Unknown model or owner.");

        if (await context.Fahrzeugs.AnyAsync(f => f.Fahrgestellnummer == dto.Vin))
            return ServiceResult<CarDto>.Conflict("A car with this VIN already exists.");

        var car = new Fahrzeug();
        Apply(dto, car);
        context.Fahrzeugs.Add(car);
        await context.SaveChangesAsync();

        return await GetCarAsync(car.Id);
    }

    public async Task<ServiceResult> UpdateCarAsync(int id, SaveCarDto dto)
    {
        var car = await context.Fahrzeugs.FindAsync(id);
        if (car is null)
            return ServiceResult.NotFound("Car not found.");

        if (!IsValidRegistrationDate(dto.FirstRegistration))
            return ServiceResult.Invalid("The first registration date is not valid.");

        if (!await ReferencesExistAsync(dto))
            return ServiceResult.Invalid("Unknown model or owner.");

        if (await context.Fahrzeugs.AnyAsync(f => f.Fahrgestellnummer == dto.Vin && f.Id != id))
            return ServiceResult.Conflict("A car with this VIN already exists.");

        Apply(dto, car);
        await context.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteCarAsync(int id)
    {
        var car = await context.Fahrzeugs.FindAsync(id);
        if (car is null)
            return ServiceResult.NotFound("Car not found.");

        if (await context.Tankfuellungs.AnyAsync(t => t.FahrzeugId == id) ||
            await context.Wartungs.AnyAsync(w => w.FahrzeugId == id))
            return ServiceResult.Conflict("The car still has fuel or maintenance entries.");

        context.Fahrzeugs.Remove(car);
        await context.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    private static bool IsValidRegistrationDate(DateTime? date)
    {
        // 1886: year of the first car
        return date is null || (date.Value.Year >= 1886 && date.Value.Date <= DateTime.Today);
    }

    private async Task<bool> ReferencesExistAsync(SaveCarDto dto)
    {
        return await context.Modells.AnyAsync(m => m.Id == dto.ModelId)
            && await context.Halters.AnyAsync(h => h.Id == dto.OwnerId);
    }

    private static void Apply(SaveCarDto dto, Fahrzeug car)
    {
        car.Fahrgestellnummer = dto.Vin;
        car.ModellId = dto.ModelId;
        car.HalterId = dto.OwnerId;
        car.Kennzeichen = dto.LicensePlate;
        car.Erstzulassung = dto.FirstRegistration;
    }
}
