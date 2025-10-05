using UnityEngine;

public class FillBuildingListUI : MonoBehaviour
{
    [SerializeField] BuildingList buildingList;

    [SerializeField] GameObject buildingSlotPrefab;

    [SerializeField] GameObject content;

    private PlayerManager playerManager;

    private void Awake()
    {
        playerManager = FindFirstObjectByType<PlayerManager>();
    }

    private void Start()
    {
        foreach (var building in buildingList.buildingList)
        {
            GameObject go = Instantiate(buildingSlotPrefab);
            BuildingSlotData slotData = go.GetComponent<BuildingSlotData>();
            slotData?.SetBuilding(building);
            go.transform.SetParent(content.transform);
        }
    }
}
