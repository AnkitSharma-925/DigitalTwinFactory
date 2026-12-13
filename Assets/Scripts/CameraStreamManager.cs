using DG.Tweening;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class CameraStreamManager : MonoBehaviour
{
    [SerializeField] List<CCTVCam> cameras = new List<CCTVCam>();
    [SerializeField] CanvasGroup miniViewCG;

    bool isOpen = false;

    private void Start()
    {
        if (ZoneManager.Instance != null) ZoneManager.Instance.ON_CameraFeed_CLICK += StreamCamera;
    }

    private void OnDestroy()
    {
        if (ZoneManager.Instance != null) ZoneManager.Instance.ON_CameraFeed_CLICK -= StreamCamera;
    }

    public void OpenCameraMiniView()
    {
        miniViewCG.DOFade(1, 1);
        isOpen = true;
    }

    public void CloseCameraMiniView()
    {
        miniViewCG.DOFade(0, 1);
        isOpen = false;
    }

    public void ToggleCameraMiniView()
    {
        if (isOpen) CloseCameraMiniView();
        else OpenCameraMiniView();
    }

    void StreamCamera(Area area)
    {
        foreach (CCTVCam camera in cameras) camera.CloseCamera();

        CCTVCam cam = cameras.Find(x => x.Area == area);
        if (cam.Equals(default)) return;
        cam.OpenCamera();
    }
}
