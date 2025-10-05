using UnityEngine;

public class DisableBuildingMod : MonoBehaviour
{
    public buildmode buildmode;

    public void Disable()
    {
        buildmode.DisableBuildingMod();
    }
}
