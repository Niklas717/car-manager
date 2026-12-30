namespace CarManager.Dtos;

public record FuelEntryDto(
    int Id,
    int CarId,
    int FuelTypeId,
    string FuelType,
    DateTime Date,
    int Mileage,
    decimal Liters,
    decimal Price);
