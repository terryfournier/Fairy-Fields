using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PopulateShopOffer : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text offerQuantityText;
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text offerPriceText;
    [SerializeField] private Image itemIconImage;

    [Header("Other data")]
    [SerializeField] public Item item;
    [SerializeField] private CurrencySprite currencySprite;

    public Color color { get; set; }

    public MarketOffer offer { get; set; }

    private PlayerManager playerManager;

    private void Start() => UpdateValues();
    private void UpdateValues()
    {
        if (offer == null) return;

        GetComponent<Image>().color = color;
        playerManager = FindFirstObjectByType<PlayerManager>();

        offerQuantityText.text = offer.quantity.ToString();
        itemNameText.text = item?.itemName;
        offerPriceText.text = offer.price.ToString();
        itemIconImage.sprite = Sprite.Create(item?.itemSprite, new Rect(0, 0, item.itemSprite.width, item.itemSprite.height), new Vector2(0.5f, 0.5f));

        currencySprite.IsDragonScale = offer.isDragonScale;
        currencySprite.UpdateCurrencySprite();
    }

    public void BuyItem()
    {
        if (playerManager.CanBuy(item.buyValue, offer.isDragonScale) && playerManager.IsEnoughtPlace(offer.quantity))
        {
            playerManager.AddItems(item, offer.quantity);
            
            if(offer.isDragonScale)
                playerManager.RemoveDragonScale(offer.price);
            else
                playerManager.RemovePlppp(offer.price);
        }
    }
}
