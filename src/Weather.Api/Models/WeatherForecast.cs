namespace Weather.Api.Models;

public class WeatherForecast
{
    public WeatherForecast()
    {
    }

    public WeatherForecast(DateOnly date, int temperatureC, string? summary)
    {
        Date = date;
        TemperatureC = temperatureC;
        Summary = summary;
    }

    public DateOnly Date { get; set; }

    public int TemperatureC { get; set; }

    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);

    public string? Summary { get; set; }

    private readonly string[] _summaries = new[] { "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Hot" };

    public WeatherForecast GetWeather()
    {
        return new WeatherForecast
    {
        Date = DateOnly.FromDateTime(DateTime.Now.AddDays(Random.Shared.Next(1, 6))),
        TemperatureC = Random.Shared.Next(-20, 55),
        Summary = _summaries[Random.Shared.Next(_summaries.Length)]
    };
    }
}
