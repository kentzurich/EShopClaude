using ApiForecast = global::WeatherForecast;
using WebForecast = EShopClaude.Web.WeatherForecast;

namespace EShopClaude.Tests;

public class WeatherForecastTests
{
    public static TheoryData<int, int> Conversions => new()
    {
        { -40, -40 },
        { -20, -4 },
        { 0, 32 },
        { 5, 41 },
        { 37, 99 },
        { 100, 212 },
    };

    [Theory]
    [MemberData(nameof(Conversions))]
    public void Web_TemperatureF_IsRoundedToNearestDegree(int celsius, int expectedFahrenheit)
    {
        var forecast = new WebForecast(new DateOnly(2026, 1, 1), celsius, null);

        Assert.Equal(expectedFahrenheit, forecast.TemperatureF);
    }

    [Theory]
    [MemberData(nameof(Conversions))]
    public void Api_TemperatureF_IsRoundedToNearestDegree(int celsius, int expectedFahrenheit)
    {
        var forecast = new ApiForecast(new DateOnly(2026, 1, 1), celsius, null);

        Assert.Equal(expectedFahrenheit, forecast.TemperatureF);
    }
}
