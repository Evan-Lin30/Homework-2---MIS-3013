using System.Text.Json;
using System.Text.Json.Serialization;

public class WeatherResponse
{
    [JsonPropertyName("temperature_2m")]
    public double Temperature { get; set; } = 0.0;
    
    [JsonPropertyName("apparent_temperature")]
    public double ApparentTemperature { get; set; } = 0.0;
    
    [JsonPropertyName("relative_humidity_2m")]
    public int Humidity { get; set; } = 0;
    
    [JsonPropertyName("wind_speed_10m")]
    public double WindSpeed { get; set; } = 0.0;

    [JsonPropertyName("weather_code")] 
    public double WeatherCode { get; set; } = 0.0;
}

public class WeatherWrapper
{
    [JsonPropertyName("current")]
    public WeatherResponse CurrentWeather { get; set; }
}

public class Program
{
    static readonly HttpClient client = new HttpClient();

    static async Task Main()
    {
        while (true)
        {
            Console.WriteLine("\n=== Weather Lookup App===");
            Console.WriteLine("\nEnter City Name (or 'exit' to quit): ");
            string city = Console.ReadLine();

            if (city == "exit") break;
            Console.WriteLine("\nEnter Latitude");
            string lat = Console.ReadLine();

            Console.WriteLine("\nEnter Longitude");
            string lon = Console.ReadLine();

            string url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current=temperature_2m,apparent_temperature,relative_humidity_2m,wind_speed_10m,weather_code";

            string json = await client.GetStringAsync(url);

            WeatherWrapper wrapper = JsonSerializer.Deserialize<WeatherWrapper>(json);
            
            double tempF = (wrapper.CurrentWeather.Temperature*1.8)+32;
            double feelsLikeF = (wrapper.CurrentWeather.ApparentTemperature*1.8)+32;
            double windMPH = (wrapper.CurrentWeather.WindSpeed*0.621371);

            string condition;
            if (wrapper.CurrentWeather.WeatherCode == 0)
                condition = "Clear Sky";
            else if (wrapper.CurrentWeather.WeatherCode >= 1 && wrapper.CurrentWeather.WeatherCode <= 3)
                condition = "Partly Cloudy";
            else if (wrapper.CurrentWeather.WeatherCode >= 61 && wrapper.CurrentWeather.WeatherCode <= 65)
                condition = "Rainy";
            else if (wrapper.CurrentWeather.WeatherCode >= 71 && wrapper.CurrentWeather.WeatherCode <= 75)
                condition = "Snowy";
            else
            {
                condition = "cloudy";
            }
            Console.WriteLine($"--- Report for {city.ToUpper()} ---");
            Console.WriteLine($"Condition: {condition}");
            Console.WriteLine($"Actual Temperature: {wrapper.CurrentWeather.Temperature:F1}°C/{tempF:F1}°F");
            Console.WriteLine($"Feels Like Temperature: {wrapper.CurrentWeather.ApparentTemperature:F1}°C/{feelsLikeF:F1}°F");
            Console.WriteLine($"Humidity: {wrapper.CurrentWeather.Humidity}%");
            Console.WriteLine($"Windspeed: {wrapper.CurrentWeather.WindSpeed:F1}km/h/{windMPH:F1}mph");
            Console.WriteLine("-------------------------------");
        }
    }
}