using TMPro;
using UnityEngine;

public class FillInventoryDataUI : MonoBehaviour
{
    [SerializeField] private PlayerManager playerData;

    [SerializeField] private TMP_Text capacityText;
    [SerializeField] private GameObject inventorySlotsHolder;
    [SerializeField] private GameObject inventorySlotPrefab;
    void Start()
    {
        playerData = FindFirstObjectByType<PlayerManager>();

        int inventorySize = 0;

        foreach(Item item in playerData.allTheItemInGame.itemList)
        {
            if (playerData.Items.ContainsKey(item))
            {
                inventorySize += playerData.Items[item];
            }
        }

        capacityText.text = $"{inventorySize} / {playerData.StockagePlace}";
        Gradient gradient = new Gradient();
        gradient.colorKeys = new GradientColorKey[] { new GradientColorKey(Color.green, 0.0f), new GradientColorKey(Color.yellow, 0.5f), new GradientColorKey(Color.red, 0.9f) };
        gradient.alphaKeys = new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(1.0f, 1.0f) };
        capacityText.color = gradient.Evaluate((float)inventorySize / playerData.StockagePlace);

        foreach (Item item in playerData.allTheItemInGame.itemList)
        {
            if (playerData.Items.ContainsKey(item) && playerData.Items[item] > 0)
            {
                GameObject inventorySlot = Instantiate(inventorySlotPrefab, inventorySlotsHolder.transform);
                inventorySlot.GetComponent<InventorySlot>().SetItem(item, playerData.Items[item]);
            }
        }
    }
}
