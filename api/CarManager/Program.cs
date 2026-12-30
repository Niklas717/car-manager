using CarManager.Models;
using CarManager.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<CarManagerContext>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("CarManager")!));
builder.Services.AddScoped<ICarService, CarService>();
builder.Services.AddScoped<IFuelEntryService, FuelEntryService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("/openapi/v1.json", "CarManager API"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
