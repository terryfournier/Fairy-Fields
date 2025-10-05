using UnityEngine;
using UnityEngine.UI;

public class FarmlandButton : MonoBehaviour
{
    [SerializeField] private Button button;

    private FarmlandPlayerController farmlandPlayerController;

    private void Start()
    {
        farmlandPlayerController = Object.FindFirstObjectByType<FarmlandPlayerController>();
    }

    public void SetSeedSelected(SO_Seed seed)
    {
        farmlandPlayerController.SetSeedSelected(seed);
    }

    public void SetHeaHarvest()
    {
        farmlandPlayerController.SetHarvest();
    }

}
