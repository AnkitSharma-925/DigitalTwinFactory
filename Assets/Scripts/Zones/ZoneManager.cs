using System;
using System.Collections.Generic;
using UnityEngine;


public class ZoneManager : MonoBehaviour
{
    public static ZoneManager Instance;
    public event Action<Area> ON_CameraFeed_CLICK;
    [SerializeField] List<BaseZoneArea> zones = new List<BaseZoneArea>();
    [SerializeField] ZoneUI zoneUI;

    Area currentArea;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void EnterAssembly() => EnterZone(Area.Assembly);
    public void EnterInspection() => EnterZone(Area.Inspection);
    public void EnterPackaging() => EnterZone(Area.Packaging);
    public void EnterStorage() => EnterZone(Area.Storage);

    public void EnterZone(Area area)
    {
        BaseZoneArea zone = zones.Find(x => x.area() == area);
        if (zone == null) return;
        zone.EnterArea();
        currentArea = area;
        zoneUI.OpenUI();
        zoneUI.Populate(currentArea);
    }

    public void ExitZone()
    {
        BaseZoneArea zone = zones.Find(x => x.area() == currentArea);
        if (zone == null) return;
        zone.ExitArea();
        zoneUI.CloseUI();
    }

    public void OpenAllLights()
    {
        foreach (BaseZoneArea zone in zones) zone.OpenLights();
    }

    public void CloseAllLights()
    {
        foreach (BaseZoneArea zone in zones) zone.CloseLights();
    }

    public void StartCamera()
    {
        ON_CameraFeed_CLICK?.Invoke(currentArea);
    }
}

