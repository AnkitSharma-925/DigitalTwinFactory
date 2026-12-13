using System;
using UnityEngine;

[Serializable]
public struct CCTVCam
{
    [SerializeField] Area area;
    [SerializeField] Camera cam;

    public Area Area => area;


    public void OpenCamera() => cam.enabled = true;

    public void CloseCamera() => cam.enabled = false;

}
