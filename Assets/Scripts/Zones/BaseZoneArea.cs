using UnityEngine;

public abstract class BaseZoneArea : MonoBehaviour
{
    public abstract Area area();

    public abstract void EnterArea();
    public abstract void ExitArea();

    public abstract void OpenLights();
    public abstract void CloseLights();

}
