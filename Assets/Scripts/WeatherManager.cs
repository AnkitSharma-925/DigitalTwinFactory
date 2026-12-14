using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class WeatherManager
{

    private Dictionary<string, string> codeToCondition = new Dictionary<string, string>
    {
        ["0"] = "Clear sky",
        ["1"] = "Mainly clear",
        ["2"] = "Partly cloudy",
        ["3"] = "Overcast",
        ["45"] = "Fog",
        ["48"] = "Depositing rime fog",
        ["51"] = "Light drizzle",
        ["53"] = "Moderate drizzle",
        ["55"] = "Dense drizzle",
        ["56"] = "Light freezing drizzle",
        ["57"] = "Dense freezing drizzle",
        ["61"] = "Slight rain",
        ["63"] = "Moderate rain",
        ["65"] = "Heavy rain",
        ["66"] = "Light freezing rain",
        ["67"] = "Heavy freezing rain",
        ["71"] = "Slight snowfall",
        ["73"] = "Moderate snowfall",
        ["75"] = "Heavy snowfall",
        ["77"] = "Snow grains",
        ["80"] = "Slight rain showers",
        ["81"] = "Moderate rain showers",
        ["82"] = "Violent rain showers",
        ["85"] = "Slight snow showers",
        ["86"] = "Heavy snow showers",
        ["95"] = "Thunderstorm",
        ["96"] = "Thunderstorm with slight hail",
        ["97"] = "Heavy thunderstorm",
        ["99"] = "Thunderstorm with heavy hail"

    };

    public Dictionary<string, string> CodeToCondition => codeToCondition;

    // default latitude and longitude for Delhi
    float latitude = 28.6897f;
    float longitude = 77.2915f;


    private string api_url = "https://api.open-meteo.com/v1/forecast?latitude=-lat-&longitude=-lon-&current=temperature_2m,relative_humidity_2m,weather_code";





    public IEnumerator GetTempInfo(Action<CurrentWeather> OnGetData)
    {
        Input.location.Start(10f, 10f);

        int maxWait = 20;

        Debug.Log($"Location enabled: {Input.location.isEnabledByUser}");

        while (Input.location.status ==
               LocationServiceStatus.Initializing && maxWait > 0)
        {
            yield return new WaitForSeconds(1);
            maxWait--;
        }

        if (maxWait <= 0 ||
            Input.location.status != LocationServiceStatus.Running)
        {
            Debug.LogError("Unable to get device location. Defaulting to Delhi");
        }
        else
        {
            latitude = Input.location.lastData.latitude;
            longitude = Input.location.lastData.longitude;
        }

        string url = api_url.Replace("-lat-", latitude.ToString()).Replace("-lon-", longitude.ToString());

        using (UnityWebRequest request =
               UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Weather API Error: " + request.error);
                yield break;
            }

            WeatherData data =
                JsonUtility.FromJson<WeatherData>(
                    request.downloadHandler.text
                );

            if (data == null || data.current == null)
            {
                Debug.LogError("Invalid weather response");
                yield break;
            }

            OnGetData?.Invoke(data.current);
        }

    }
}
