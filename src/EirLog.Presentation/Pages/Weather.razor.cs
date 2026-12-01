using System.Net.Http.Json;
using EirLog.Shared.Weather;
using Microsoft.AspNetCore.Components;

namespace EirLog.Presentation.Pages;

public partial class Weather
{
    [Inject] private HttpClient Http { get; set; } = default!;

    private WeatherForecast[]? forecasts;

    protected override async Task OnInitializedAsync()
    {
        // calls api looking for WeatherForecast objects
        forecasts = await Http.GetFromJsonAsync<WeatherForecast[]>("api/weatherforecast");
    }
}
