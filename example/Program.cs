
using System;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;

public class WeatherResponse
{
    [JsonPropertyName("time")]
    public string[] Time { get; set; }

    [JsonPropertyName("temperature_2m_max")]
    public double[] TemperatureMax { get; set; }

    [JsonPropertyName("temperature_2m_min")]
    public double[] TemperatureMin { get; set; }

    [JsonPropertyName("precipitation_probability_max")]
    public int[] Precipitation { get; set; }

    [JsonPropertyName("wind_speed_10m_max")]
    public double[] WindSpeed { get; set; }
}

public class WeatherWrapper
{
    [JsonPropertyName("daily")]
    public WeatherResponse Daily { get; set; }
}

public class DailyForecast
{
    public string Date { get; set; }
    public double High { get; set; }
    public double Low { get; set; }
    public int Precipitation { get; set; }
    public double WindSpeed { get; set; }
    public string Recommendation { get; set; }
    public string Reason { get; set; }

    public DailyForecast(string date, double high, double low, int precipitation, double windSpeed)
    {
        Date = date;
        High = high;
        Low = low;
        Precipitation = precipitation;
        WindSpeed = windSpeed;
    }

    public void Evaluate(double minTemp, double maxTemp, int maxPrec, double maxWind)
    {
        int badConditions = 0;
        Reason = "";

        if (Low < minTemp)
        {
            badConditions++;
            Reason += "Temperature is too low. ";
        }

        if (High > maxTemp)
        {
            badConditions++;
            Reason += "Temperature is too high. ";
        }

        if (Precipitation > maxPrec)
        {
            badConditions++;
            Reason += "Precipitation exceeds preference. ";
        }

        if (WindSpeed > maxWind)
        {
            badConditions++;
            Reason += "Wind speed exceeds preference. ";
        }

        if (badConditions >= 3)
        {
            Recommendation = "Not Recommended";
        }
        else if (badConditions >= 1)
        {
            Recommendation = "Acceptable";
        }
        else
        {
            Recommendation = "Recommended";
            Reason = "All conditions meet preferences.";
        }
    }
}

public class Program
{
    static readonly HttpClient client = new HttpClient();

    static async Task Main()
    {
        while (true)
        {
            Console.WriteLine("\n===== OUTDOOR ACTIVITY PLANNER =====");
            Console.WriteLine("1. Norman, Oklahoma");
            Console.WriteLine("2. Dallas, Texas");
            Console.WriteLine("3. Denver, Colorado");
            Console.Write("Select a location: ");

            int choice = Convert.ToInt32(Console.ReadLine());

            string city = "";
            string lat = "";
            string lon = "";

            if (choice == 1)
            {
                city = "Norman, Oklahoma";
                lat = "35.22";
                lon = "-97.44";
            }
            else if (choice == 2)
            {
                city = "Dallas, Texas";
                lat = "32.78";
                lon = "-96.80";
            }
            else if (choice == 3)
            {
                city = "Denver, Colorado";
                lat = "39.74";
                lon = "-104.99";
            }
            else
            {
                Console.WriteLine("Invalid location. Try again.");
                continue;
            }

            Console.Write("\nEnter Outdoor Activity: ");
            string activity = Console.ReadLine();

            Console.Write("Enter Minimum Temperature (F): ");
            double minTemp = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Maximum Temperature (F): ");
            double maxTemp = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Maximum Precipitation Probability (%): ");
            int maxPrec = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Maximum Wind Speed (mph): ");
            double maxWind = Convert.ToDouble(Console.ReadLine());

            string url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&daily=temperature_2m_max,temperature_2m_min,precipitation_probability_max,wind_speed_10m_max&temperature_unit=fahrenheit&wind_speed_unit=mph&timezone=America%2FChicago&forecast_days=7";

            string json = await client.GetStringAsync(url);

            WeatherWrapper wrapper = JsonSerializer.Deserialize<WeatherWrapper>(json);

            DailyForecast[] forecasts = new DailyForecast[7];

            int recommended = 0;
            int acceptable = 0;
            int notRecommended = 0;

            for (int i = 0; i < 7; i++)
            {
                forecasts[i] = new DailyForecast(
                    wrapper.Daily.Time[i],
                    wrapper.Daily.TemperatureMax[i],
                    wrapper.Daily.TemperatureMin[i],
                    wrapper.Daily.Precipitation[i],
                    wrapper.Daily.WindSpeed[i]
                );

                forecasts[i].Evaluate(minTemp, maxTemp, maxPrec, maxWind);

                if (forecasts[i].Recommendation == "Recommended")
                    recommended++;
                else if (forecasts[i].Recommendation == "Acceptable")
                    acceptable++;
                else
                    notRecommended++;
            }

            Console.WriteLine("\n===== WEATHER REPORT =====");
            Console.WriteLine("Location: " + city);
            Console.WriteLine("Activity: " + activity);

            Console.WriteLine("\n===== DAILY FORECAST =====");

            for (int i = 0; i < 7; i++)
            {
                Console.WriteLine("\nDate: " + forecasts[i].Date);
                Console.WriteLine("High: " + forecasts[i].High + " F");
                Console.WriteLine("Low: " + forecasts[i].Low + " F");
                Console.WriteLine("Precipitation: " + forecasts[i].Precipitation + "%");
                Console.WriteLine("Wind Speed: " + forecasts[i].WindSpeed + " mph");
                Console.WriteLine("Recommendation: " + forecasts[i].Recommendation);
                Console.WriteLine("Reason: " + forecasts[i].Reason);
            }

            Console.WriteLine("\n===== SUMMARY =====");
            Console.WriteLine("Recommended: " + recommended);
            Console.WriteLine("Acceptable: " + acceptable);
            Console.WriteLine("Not Recommended: " + notRecommended);

            Console.Write("\nWould you like to save this report? (Y/N): ");
            string save = Console.ReadLine();

            if (save.ToUpper() == "Y")
            {
                using (StreamWriter file = new StreamWriter("WeatherReport.txt"))
                {
                    file.WriteLine("OUTDOOR ACTIVITY PLANNER REPORT");
                    file.WriteLine("Location: " + city);
                    file.WriteLine("Activity: " + activity);

                    file.WriteLine("\nUSER PREFERENCES");
                    file.WriteLine("Minimum Temperature: " + minTemp + " F");
                    file.WriteLine("Maximum Temperature: " + maxTemp + " F");
                    file.WriteLine("Maximum Precipitation: " + maxPrec + "%");
                    file.WriteLine("Maximum Wind Speed: " + maxWind + " mph");

                    file.WriteLine("\nDAILY FORECAST");

                    for (int i = 0; i < 7; i++)
                    {
                        file.WriteLine("\nDate: " + forecasts[i].Date);
                        file.WriteLine("High: " + forecasts[i].High + " F");
                        file.WriteLine("Low: " + forecasts[i].Low + " F");
                        file.WriteLine("Precipitation: " + forecasts[i].Precipitation + "%");
                        file.WriteLine("Wind Speed: " + forecasts[i].WindSpeed + " mph");
                        file.WriteLine("Recommendation: " + forecasts[i].Recommendation);
                        file.WriteLine("Reason: " + forecasts[i].Reason);
                    }

                    file.WriteLine("\nSUMMARY");
                    file.WriteLine("Recommended: " + recommended);
                    file.WriteLine("Acceptable: " + acceptable);
                    file.WriteLine("Not Recommended: " + notRecommended);

                    file.WriteLine("\nWeather Data Provider: Open-Meteo");
                    file.WriteLine("https://open-meteo.com/en/docs");
                }

                Console.WriteLine("Report saved to WeatherReport.txt.");
            }

            Console.Write("\nWould you like to evaluate another activity? (Y/N): ");
            string another = Console.ReadLine();

            if (another.ToUpper() != "Y")
            {
                Console.WriteLine("\nThank you for using the Outdoor Activity Planner.");
                Console.WriteLine("Weather data provider: Open-Meteo.");
                break;
            }
        }
    }
}