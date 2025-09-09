using System.Net.Http.Json;
using FluentAssertions;
using Weather.Api.DTOs;

namespace Weather.Api.Tests.Integration.WeatherController;

[Collection("Api Collection Factory")]
public class GetWeatherControllerTests
{
    private readonly HttpClient _httpClient;
    public GetWeatherControllerTests(WeatherApiCollectionFactory factory)
    {
        _httpClient = factory.CreateClient();
        _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
    }

    [Fact]
    public async Task Get_Weather_WhenIdIsPassed()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var response = await _httpClient.GetAsync($"WeatherForecast/{id}");        

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        var responseData = await response.Content.ReadFromJsonAsync<WeatherForecastDto>();
        responseData?.Id.Should().Be(id);
    }

    [Fact]
    public async Task Get_WeathersList_ReturnSuccess()
    {
        // Act
        var response = await _httpClient.GetAsync("WeatherForecast");
        var list = await response.Content.ReadFromJsonAsync<List<WeatherForecastDto>>();

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        list.Should().HaveCountGreaterThan(0);
    }
}
