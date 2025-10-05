using UnityEngine;

public class Sickle : MonoBehaviour
{
    public FarmlandPlayerController farmlandPlayerController;

    public void SetHeaHarvest()
    {
        farmlandPlayerController.SetHarvest();
    }
}
