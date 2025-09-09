using Microsoft.AspNetCore.Mvc;
using Weather.Api.DTOs;
using Weather.Api.Models;

namespace Weather.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private static readonly string[] Summaries = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    private readonly ILogger<WeatherForecastController> _logger;

    public WeatherForecastController(ILogger<WeatherForecastController> logger)
    {
        _logger = logger;
    }

    [HttpGet(Name = "GetWeatherForecasts")]
    public IEnumerable<WeatherForecastDto> GetAll()
    {
        return Enumerable.Range(1, 5).Select(index => new WeatherForecastDto
        {
            Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            TemperatureC = Random.Shared.Next(-20, 55),
            Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        })
        .ToArray();
    }

    [HttpGet("{id}", Name = "GetWeatherForecast")]
    public WeatherForecastDto Get(Guid id)
    {
        var model = new WeatherForecast().GetWeather();
        return new WeatherForecastDto
        {
            Id = id,
            Date = model.Date,
            TemperatureC = model.TemperatureC,
            Summary = model.Summary
        };
    }

    [HttpPost(Name = "CreateWeatherForecast")]
    public WeatherForecast Create(WeatherForecastDto dto)
    {
        return new WeatherForecast(dto.Date, dto.TemperatureC, dto.Summary);
    }
}
