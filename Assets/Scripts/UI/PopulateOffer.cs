

using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class PopulateOffer : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text offerQuantityText;
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text offerPriceText;
    [SerializeField] private Image itemIconImage;

    [Header("Other data")]
    [SerializeField] private ItemList itemList;
    [SerializeField] private Button buyButton;

    private PlayerManager playerManager;

    public Color color { get; set; }

    public MarketOffer offer { get; set; }

    private void Start() => UpdateValues();
    private void UpdateValues()
    {
        if (offer == null) return;

        playerManager = FindFirstObjectByType<PlayerManager>();

        GetComponent<Image>().color = color;

        buyButton.onClick.AddListener(() => StartCoroutine(PerformBuy()));

        offerQuantityText.text = offer.quantity.ToString();
        itemNameText.text = itemList.SearchByID(offer.itemID)?.itemName;
        offerPriceText.text = offer.price.ToString();
        itemIconImage.sprite = Sprite.Create(itemList.SearchByID(offer.itemID)?.itemSprite, new Rect(0, 0, itemList.SearchByID(offer.itemID).itemSprite.width, itemList.SearchByID(offer.itemID).itemSprite.height), new Vector2(0.5f, 0.5f));
    }

    IEnumerator PerformBuy()
    {
        if (playerManager.DragonScale < offer.price || !playerManager.IsEnoughtPlace(offer.quantity))
        {
            yield break;
        }

        playerManager.RemoveDragonScale(offer.price);
        playerManager.AddItems(itemList.SearchByID(offer.itemID), offer.quantity);

        List<IMultipartFormSection> form = new();
        form.Add(new MultipartFormDataSection("offerid", offer.offerID.ToString()));

        using (UnityWebRequest request = UnityWebRequest.Post("http://82.65.198.80:8080/unity/buyonmarket.php", form))
        {
            yield return request.SendWebRequest();

            Debug.Log(request.downloadHandler.text);

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Couldn't delete market offer");
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}
