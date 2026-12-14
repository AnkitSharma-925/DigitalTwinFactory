using NUnit.Framework;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ZoneUI : BaseUI
{
    [SerializeField] Area area;
    [Header("Occupancy")]
    [SerializeField] TextMeshProUGUI totalPeople;
    [SerializeField] Slider peopleSlider;

    [Header("Machine")]
    [SerializeField] int totalMachines;
    [SerializeField] TextMeshProUGUI running;
    [SerializeField] TextMeshProUGUI idle;
    [SerializeField] TextMeshProUGUI fault;
    [SerializeField] TextMeshProUGUI offline;
    [SerializeField] Image runningImg;
    [SerializeField] Image idleImg;
    [SerializeField] Image faultImg;
    [SerializeField] Image offlineImg;

    [Header("Peak Hours")]
    [SerializeField] List<Slider> hourSliders;

    [Header("Footfall")]
    [SerializeField] TextMeshProUGUI employees;
    [SerializeField] TextMeshProUGUI workers;
    [SerializeField] TextMeshProUGUI unknown;

    [SerializeField] FootFallSO footFallSO;

    private int currentE, currentW;


    [ContextMenu("Populate")]
    public void Populate(Area a)
    {
        area = a;
        currentE = UnityEngine.Random.Range(0, footFallSO.GetEmployeesAt(area));
        currentW = UnityEngine.Random.Range(0, footFallSO.GetWorkersAt(area));
        PopulateOccupancy();
        PopulateMachine();
        PopulateHours();
        PopulateFootFall();
    }

    void PopulateOccupancy()
    {
        int totalP = footFallSO.GetPeopleAt(area);
        int currentP = currentW + currentE;
        totalPeople.text = $"{currentP} / {totalP}";
        peopleSlider.maxValue = totalP;
        peopleSlider.value = currentP;
    }

    void PopulateMachine()
    {
        int n_run = (int) (UnityEngine.Random.value * totalMachines);
        int r_idle = (int)(UnityEngine.Random.Range(n_run, totalMachines));
        int r_fault = (int)(UnityEngine.Random.Range(r_idle, totalMachines));
        int r_offline = totalMachines;

        int n_idle = r_idle - n_run;
        int n_fault = r_fault - r_idle;
        int n_offline = r_offline - r_fault;

        running.text = $"{n_run}";
        idle.text = $"{n_idle}";
        fault.text = $"{n_fault}";
        offline.text = $"{n_offline}";

        runningImg.fillAmount = (float)n_run / totalMachines;
        idleImg.fillAmount = (float)r_idle/ totalMachines;
        faultImg.fillAmount = (float)r_fault / totalMachines;
        offlineImg.fillAmount = (float)r_offline / totalMachines;
    }

    void PopulateHours()
    {
        foreach (var hour in hourSliders)
        {
            hour.value = UnityEngine.Random.value;
        }
    }

    void PopulateFootFall()
    {
        int totalE = footFallSO.GetEmployeesAt(area);
        int totalW = footFallSO.GetWorkersAt(area);
        employees.text = $"{currentE} / {totalE}";
        workers.text = $"{currentW} / {totalW}";
        unknown.text = $"{(int)(UnityEngine.Random.value * 10)}";
    }

}
