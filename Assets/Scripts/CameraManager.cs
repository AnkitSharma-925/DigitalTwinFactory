using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] CinemachineCamera overviewCam;
    [SerializeField] CinemachineCamera factoryCam;
    [SerializeField] List<AreaCamera> areaCameras = new List<AreaCamera>();

    public void ToOverview()
    {
        factoryCam.Priority = 0;
        overviewCam.Priority = 1;
    }

    public void ToFactory()
    {
        factoryCam.Priority = 1;
        overviewCam.Priority = 0;
    }

    public void OpenAreaCam(Area area)
    {
        foreach (AreaCamera cam in areaCameras) cam.DisableCam();

        AreaCamera camera = areaCameras.Find(x => x.Area == area);
        if (camera.Equals(default)) return;
        camera.EnableCam();
        factoryCam.Priority = 0;
    }

    public void CloseAreaCam()
    {
        foreach (AreaCamera cam in areaCameras) cam.DisableCam();
        factoryCam.Priority = 1;
    }
}


[Serializable]
public struct AreaCamera
{
    [SerializeField] Area area;
    [SerializeField] CinemachineCamera cam;
    public Area Area => area;

    public void EnableCam() => cam.Priority = 1;
    public void DisableCam() => cam.Priority = 0;
}