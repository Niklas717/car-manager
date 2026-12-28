using CarManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarManager.Controllers;

[ApiController]
[Route("api/fahrzeuge")]
public class FahrzeugeController(CarManagerContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Fahrzeug>>> GetCars()
    {
        return await context.Fahrzeugs.AsNoTracking().ToListAsync();
    }
}
