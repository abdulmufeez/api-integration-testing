using System.Net.Http.Json;
using Bogus;
using FluentAssertions;
using Weather.Api.DTOs;

namespace Weather.Api.Tests.Integration.WeatherController;

public class CreateWeatherControllerTests : IClassFixture<WeatherApiFactory>
{
    private static readonly Guid _id = Guid.NewGuid();
    private readonly Faker<WeatherForecastDto> _fakeWeatherGenerator =
        new Faker<WeatherForecastDto>()
            .RuleFor(x => x.Id, _id)
            .RuleFor(x => x.Date, faker => faker.Date.FutureDateOnly())
            .RuleFor(x => x.TemperatureC, faker => faker.Random.Int())
            .RuleFor(x => x.Summary, faker => faker.Lorem.Paragraph());
    private readonly HttpClient _httpClient;
    public CreateWeatherControllerTests(WeatherApiFactory apiFactory)
    {
        _httpClient = apiFactory.CreateClient();
        _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
    }

    [Fact]
    public async Task Create_Weather_WhenDataIsCorrect()
    {
        // Arange
        var data = _fakeWeatherGenerator.Clone().RuleFor(x => x.Id, (Guid?)null).Generate();

        // Act
        var response = await _httpClient.PostAsJsonAsync("WeatherForecast", data);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        var responseData = await response.Content.ReadFromJsonAsync<WeatherForecastDto>();
        responseData?.Should().BeEquivalentTo(data);        
    }
}
