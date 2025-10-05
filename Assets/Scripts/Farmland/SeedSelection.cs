using UnityEngine;

public class SeedSelection : MonoBehaviour
{
    public FarmlandPlayerController farmlandPlayerController;

    public void SetSeedSelected(SO_Seed seed)
    {
        if (PlayerManager.instance.GetItemAmount(seed.seedItem) > 0)
        {
            farmlandPlayerController.SetSeedSelected(seed);
        }  
    }
}
