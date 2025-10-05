using UnityEngine;

public class CheatButtonManager : MonoBehaviour
{
    [SerializeReference] buildmode buildMode;

    PlayerManager gameManager;

    public void DragonScaleUp()
    {
        PlayerManager.instance.DragonScale +=500;
        Debug.Log("DragonScale : " + PlayerManager.instance.DragonScale);
    }

    public void DragonScaleDown()
    {
        PlayerManager.instance.DragonScale -= 500;
        Debug.Log("DragonScale : " + PlayerManager.instance.DragonScale);
    }

    public void MagicPowderUp()
    {
        PlayerManager.instance.MagicPowder += 500;
        Debug.Log("MagicPowder : " + PlayerManager.instance.MagicPowder);
    }

    public void MagicPowderDown()
    {
        PlayerManager.instance.MagicPowder -= 500;
        Debug.Log("MagicPowder : " + PlayerManager.instance.MagicPowder);
    }

    public void ChangeBuildMode()
    {
        buildMode.isBuilding = !buildMode.isBuilding;
    }
}
