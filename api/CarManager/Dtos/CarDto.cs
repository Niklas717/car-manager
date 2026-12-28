namespace CarManager.Dtos;

public record CarDto(
    int Id,
    string Vin,
    string Manufacturer,
    string Model,
    string Owner,
    string? LicensePlate,
    DateTime? FirstRegistration);
