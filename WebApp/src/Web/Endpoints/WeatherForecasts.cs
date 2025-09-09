using Microsoft.AspNetCore.Http.HttpResults;
using WebApp.Application.WeatherForecasts.Queries.GetWeatherForecasts;

namespace WebApp.Web.Endpoints;
public class WeatherForecasts : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder groupBuilder)
    {

        groupBuilder.MapGet(GetWeatherForecasts);
    }

    public async Task<Ok<IEnumerable<WeatherForecast>>> GetWeatherForecasts(ISender sender)
    {
        var forecasts = await sender.Send(new GetWeatherForecastsQuery());

        return TypedResults.Ok(forecasts);
    }

}
