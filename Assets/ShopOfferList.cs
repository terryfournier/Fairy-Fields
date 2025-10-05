using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(VerticalLayoutGroup))] //Automaticaly add a Vertical Layout Group component
public class ShopOfferList : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private ItemList itemList;
    [SerializeField] private ShopOffersList shopList;

    [SerializeField] Transform ingameShop;

    private VerticalLayoutGroup verticalLayoutGroup;

    private void Start()
    {
        verticalLayoutGroup = GetComponent<VerticalLayoutGroup>();

        FillShop();
    }

    void FillShop()
    {
        bool even = true;
        foreach (var shopOffer in shopList.shopOfferList)
        {
            int finalPrice = (shopOffer.isDragonScale ? shopOffer.item.buyValue : shopOffer.item.buyValuePerlinpinpin) * shopOffer.quantity;

            if (finalPrice <= 0) continue;

            MarketOffer offer = new MarketOffer(0, shopOffer.item.itemID, shopOffer.quantity, finalPrice);
            offer.isDragonScale = shopOffer.isDragonScale;
            GameObject go = CreatePrefab(offer, even);
            go.transform.SetParent(ingameShop, false);
            even = !even;
        }
    }

    GameObject CreatePrefab(MarketOffer offer, bool even)
    {
        GameObject go = Instantiate(prefab);

        PopulateShopOffer populateOffer = go.GetComponent<PopulateShopOffer>();
        populateOffer.color = even ? new Color(0.78039f, 0.7137255f, 0.5254902f, 1f) : new Color(0.5471698f, 0.4841558f, 0.3122997f, 1f);
        populateOffer.offer = offer;
        populateOffer.item = itemList.SearchByID(offer.itemID);

        return go;
    }
}
