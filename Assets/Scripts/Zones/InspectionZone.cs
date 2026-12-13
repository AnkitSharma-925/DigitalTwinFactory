using DG.Tweening;
using NUnit.Framework;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class InspectionZone : BaseZoneArea
{
    [SerializeField] List<Light> lights;

    [SerializeField] CinemachineCamera cam;

    public override Area area() => Area.Inspection;



    public override void OpenLights()
    {
        foreach (Light light in lights)
        {
            light.DOKill();
            light.DOIntensity(180, 1).SetEase(Ease.InQuart);
        }
    }

    public override void CloseLights()
    {

        foreach (Light light in lights)
        {
            light.DOKill();
            light.DOIntensity(0, 1);
        }
    }

    public override void EnterArea()
    {
        cam.Priority = 1;
    }

    public override void ExitArea()
    {
        cam.Priority = 0;
    }

}
