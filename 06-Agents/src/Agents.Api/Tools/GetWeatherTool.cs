namespace Agents.Api.Tools;

/// <summary>
/// Demo tool: returns mock weather for a city.
/// In production, call a real weather API.
/// </summary>
public static class GetWeatherTool
{
    public const string Name = "get_weather";

    public static string Execute(string city)
    {
        if (string.IsNullOrWhiteSpace(city))
            return "Error: city is required";

        var rng = new Random(city.GetHashCode());
        var temp = rng.Next(5, 35);
        var conditions = new[] { "Sunny", "Cloudy", "Rainy", "Partly cloudy", "Windy" };
        var condition = conditions[rng.Next(conditions.Length)];

        return $"Weather in {city}: {temp}°C, {condition}.";
    }
}
