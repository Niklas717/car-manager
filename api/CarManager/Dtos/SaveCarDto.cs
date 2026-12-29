using System.ComponentModel.DataAnnotations;

namespace CarManager.Dtos;

public record SaveCarDto(
    [RegularExpression("^[A-HJ-NPR-Za-hj-npr-z0-9]{17}$", ErrorMessage = "The VIN must have 17 letters or digits without I, O and Q.")] string Vin,
    int ModelId,
    int OwnerId,
    [StringLength(15)] string? LicensePlate,
    DateTime? FirstRegistration);
