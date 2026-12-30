using CarManager.Dtos;
using CarManager.Services;
using Microsoft.AspNetCore.Mvc;

namespace CarManager.Controllers;

[Route("api/fuel-entries")]
public class FuelEntriesController(IFuelEntryService fuelEntryService) : ApiControllerBase
{
    /// <summary>
    /// Returns all fuel entries, newest first.
    /// </summary>
    /// <param name="carId">Optional id of a car to return only its entries.</param>
    /// <returns>200 with the list of entries, or 404 if the car does not exist.</returns>
    [HttpGet]
    public async Task<ActionResult<List<FuelEntryDto>>> GetFuelEntries(int? carId)
    {
        return GenerateActionResult(await fuelEntryService.GetFuelEntriesAsync(carId));
    }

    /// <summary>
    /// Returns a single fuel entry.
    /// </summary>
    /// <param name="id">Id of the entry.</param>
    /// <returns>200 with the entry, or 404 if it does not exist.</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<FuelEntryDto>> GetFuelEntry(int id)
    {
        return GenerateActionResult(await fuelEntryService.GetFuelEntryAsync(id));
    }

    /// <summary>
    /// Creates a new fuel entry.
    /// </summary>
    /// <param name="dto">Data of the new entry.</param>
    /// <returns>201 with the created entry, or 400 for invalid data or an unknown car or fuel type.</returns>
    [HttpPost]
    public async Task<ActionResult<FuelEntryDto>> CreateFuelEntry(SaveFuelEntryDto dto)
    {
        var result = await fuelEntryService.CreateFuelEntryAsync(dto);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetFuelEntry), new { id = result.Data!.Id }, result.Data)
            : GenerateActionResult(result).Result!;
    }

    /// <summary>
    /// Updates an existing fuel entry.
    /// </summary>
    /// <param name="id">Id of the entry.</param>
    /// <param name="dto">New data of the entry.</param>
    /// <returns>204 on success, 400 for invalid data or an unknown car or fuel type, or 404 if the entry does not exist.</returns>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateFuelEntry(int id, SaveFuelEntryDto dto)
    {
        return GenerateActionResult(await fuelEntryService.UpdateFuelEntryAsync(id, dto));
    }

    /// <summary>
    /// Deletes a fuel entry.
    /// </summary>
    /// <param name="id">Id of the entry.</param>
    /// <returns>204 on success, or 404 if the entry does not exist.</returns>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteFuelEntry(int id)
    {
        return GenerateActionResult(await fuelEntryService.DeleteFuelEntryAsync(id));
    }
}
