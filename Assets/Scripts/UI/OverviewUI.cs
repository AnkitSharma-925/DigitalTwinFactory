using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class OverviewUI : BaseUI
{
    [Header("Weather")]
    [SerializeField] TextMeshProUGUI temp;
    [SerializeField] TextMeshProUGUI humid;
    [SerializeField] TextMeshProUGUI condition;
    [SerializeField] TextMeshProUGUI info;

    [Header("Occupancy")]
    [SerializeField] TextMeshProUGUI employees;
    [SerializeField] TextMeshProUGUI workers;

    [Header("Footfall")]
    [SerializeField] TextMeshProUGUI assembly;
    [SerializeField] TextMeshProUGUI inspection;
    [SerializeField] TextMeshProUGUI packaging;
    [SerializeField] TextMeshProUGUI storage;

    [Header("References")]
    [SerializeField] FootFallSO footFallSO;
    
    WeatherManager weatherManager = new WeatherManager();
    
    Coroutine CO_WeatherRoutine;

    


    public void Populate()
    {
        info.text = string.Empty;
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            Debug.Log("No network");
            info.text = "No network";
        }
        else
        {
            if (CO_WeatherRoutine != null) StopCoroutine(CO_WeatherRoutine);
            CO_WeatherRoutine = StartCoroutine(weatherManager.GetTempInfo(UpdateTempUI));
        }

        employees.text = $"{footFallSO.GetTotalEmployees()}";
        workers.text = $"{footFallSO.GetTotalWorkers()}";

        assembly.text = $"{footFallSO.GetPeopleAt(Area.Assembly)}";
        inspection.text = $"{footFallSO.GetPeopleAt(Area.Inspection)}";
        packaging.text = $"{footFallSO.GetPeopleAt(Area.Packaging)}";
        storage.text = $"{footFallSO.GetPeopleAt(Area.Storage)}";
    }

    void UpdateTempUI(CurrentWeather weather)
    {
        temp.text = $"{weather.temperature_2m} C";
        humid.text = $"{weather.relative_humidity_2m}";
        condition.text = weatherManager.CodeToCondition.GetValueOrDefault(weather.weather_code.ToString());

    }

    

    
}
