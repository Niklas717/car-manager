using System.ComponentModel.DataAnnotations;

namespace CarManager.Dtos;

public record SaveCarDto(
    [StringLength(17, MinimumLength = 17)] string Vin,
    int ModelId,
    int OwnerId,
    [StringLength(15)] string? LicensePlate,
    DateTime? FirstRegistration);
