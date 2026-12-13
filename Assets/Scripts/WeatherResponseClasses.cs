
[System.Serializable]
public class WeatherData
{
    public CurrentWeather current;
}

[System.Serializable]
public class CurrentWeather
{
    public float temperature_2m;
    public int relative_humidity_2m;
    public int weather_code;
}

