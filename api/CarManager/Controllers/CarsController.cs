using CarManager.Dtos;
using CarManager.Services;
using Microsoft.AspNetCore.Mvc;

namespace CarManager.Controllers;

[Route("api/cars")]
public class CarsController(ICarService carService) : ApiControllerBase
{
    /// <summary>
    /// Returns all cars.
    /// </summary>
    /// <returns>200 with the list of cars.</returns>
    [HttpGet]
    public async Task<ActionResult<List<CarDto>>> GetCars()
    {
        return GenerateActionResult(await carService.GetCarsAsync());
    }
    /// <summary>
    /// Returns a single car.
    /// </summary>
    /// <param name="id">Id of the car.</param>
    /// <returns>200 with the car, or 404 if it does not exist.</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CarDto>> GetCar(int id)
    {
        return GenerateActionResult(await carService.GetCarAsync(id));
    }
    /// <summary>
    /// Creates a new car.
    /// </summary>
    /// <param name="dto">Data of the new car.</param>
    /// <returns>201 with the created car, 400 for invalid data or an unknown model or owner, or 409 if the VIN already exists.</returns>
    [HttpPost]
    public async Task<ActionResult<CarDto>> CreateCar(SaveCarDto dto)
    {
        var result = await carService.CreateCarAsync(dto);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetCar), new { id = result.Data!.Id }, result.Data)
            : GenerateActionResult(result).Result!;
    }
    /// <summary>
    /// Updates an existing car.
    /// </summary>
    /// <param name="id">Id of the car.</param>
    /// <param name="dto">New data of the car.</param>
    /// <returns>204 on success, 400 for invalid data or an unknown model or owner, 404 if the car does not exist, or 409 if the VIN already exists.</returns>
    [HttpPut("{id:int}")]
    public async Task<ActionResult> UpdateCar(int id, SaveCarDto dto)
    {
        return GenerateActionResult(await carService.UpdateCarAsync(id, dto));
    }
    /// <summary>
    /// Deletes a car.
    /// </summary>
    /// <param name="id">Id of the car.</param>
    /// <returns>204 on success, 404 if the car does not exist, or 409 if it still has fuel or maintenance entries.</returns>
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeleteCar(int id)
    {
        return GenerateActionResult(await carService.DeleteCarAsync(id));
    }
}
