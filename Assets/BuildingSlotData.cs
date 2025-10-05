using TMPro;
using UnityEngine;

public class BuildingSlotData : MonoBehaviour
{
    [SerializeField] TMP_Text price;
    [SerializeField] UIImageAnimator animator;

    private Building building;

    public void SetBuilding(Building building)
    {
        this.building = building;
        price.text = building.cost.ToString();
        animator.sprites = building.buildMenuAnimationSprites;
    }

    public void SelectBuilding()
    {
        if(building == null) return;

        buildmode bm = FindFirstObjectByType<buildmode>();

        if (building == null) return;

        bm.EnableBuildingMod();
        bm.wantedBuilding = building.enumValue;
    }
}
