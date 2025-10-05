using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    [SerializeField] private TMP_Text itemQuantity;

    [SerializeField] private GameObject sellingInterfacePrefab;

    public Item TheItem { get; private set; }

    public void SetItem(Item item, int count)
    {
        itemQuantity.text = count.ToString();
        GetComponent<Image>().sprite = Sprite.Create(item.itemSprite, new Rect(0, 0, item.itemSprite.width, item.itemSprite.height), new Vector2(0.5f, 0.5f));
        TheItem = item;
    }

    public void OpenSellingInterface()
    {
        InterfaceLink interfaceLink = GetComponent<InterfaceLink>();
        sellingInterfacePrefab.GetComponent<ItemSelection>().SelectedItem = TheItem;
        interfaceLink.interfacePrefab = sellingInterfacePrefab;
        interfaceLink.OpenInterface();
    }
}
