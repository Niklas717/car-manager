using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CarManager.Dtos;

public record SaveFuelEntryDto(
    [property: JsonRequired] int CarId,
    [property: JsonRequired] int FuelTypeId,
    [property: JsonRequired] DateTime Date,
    [property: JsonRequired][Range(0, int.MaxValue)] int Mileage,
    [property: JsonRequired][Range(0.01, 9999.99)] decimal Liters,
    [property: JsonRequired][Range(0, 99999999.99)] decimal Price);
