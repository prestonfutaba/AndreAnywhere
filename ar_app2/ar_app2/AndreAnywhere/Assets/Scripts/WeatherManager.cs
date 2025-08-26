using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using System;

public static class WeatherManager
{
    private static readonly string[] weatherKeywords = {
        "weather", "rain", "sunny", "temperature", "hot", "cold", "umbrella", "forecast"
    };

    public static bool IsWeatherQuery(string input)
    {
        input = input.ToLower();
        foreach (string keyword in weatherKeywords)
        {
            if (input.Contains(keyword))
                return true;
        }
        return false;
    }

    public static IEnumerator GetWeatherInfo(Action<string> callback)
    {
        string latitude = "34.0689";   // UCLA
        string longitude = "-118.4452";

        string url = $"https://api.open-meteo.com/v1/forecast?latitude={latitude}&longitude={longitude}&current_weather=true";

        UnityWebRequest req = UnityWebRequest.Get(url);
        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Weather API request failed: " + req.error);
            callback("[Weather unavailable]");
        }
        else
        {
            string json = req.downloadHandler.text;
            Debug.Log("Weather raw response: " + json);
            callback(ParseWeatherResponse(json));
        }
    }

    private static string ParseWeatherResponse(string json)
    {
        try
        {
            WeatherData weatherData = JsonUtility.FromJson<WeatherData>(FixJson(json));
            if (weatherData != null && weatherData.current_weather != null)
            {
                float temp = weatherData.current_weather.temperature;
                float wind = weatherData.current_weather.windspeed;
                return $"It's currently {temp}°C with {wind} km/h winds.";
            }
        }
        catch
        {
            Debug.LogWarning("Failed to parse weather data.");
        }
        return "[Weather data error]";
    }

    private static string FixJson(string rawJson)
    {
        return rawJson.Replace("\"is_day\":1", "\"is_day\":\"1\"").Replace("\"is_day\":0", "\"is_day\":\"0\"");
    }

    [System.Serializable]
    private class WeatherData
    {
        public CurrentWeather current_weather;
    }

    [System.Serializable]
    private class CurrentWeather
    {
        public float temperature;
        public float windspeed;
    }
}
