using UnityEngine;

public class UpgradeButton : MonoBehaviour
{
    [HideInInspector] public Buildings building;
    
    public void UpgradeBuilding()
    {
        building?.GetComponent<Buildings>().Upgrade();
    }

}
