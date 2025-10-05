using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ItemSelection : MonoBehaviour
{
    [SerializeField] private Image itemSprite;
    [SerializeField] private TMP_Text itemName;

    [SerializeField] private TMP_InputField quantityField;
    [SerializeField] private TMP_InputField priceField;

    [SerializeField] private TMP_Text errorMessage;

    [SerializeField] private Button sellButton;

    [SerializeField] private string url;

    public Item SelectedItem;
    public PlayerManager PlayerData;

    void Start()
    {
        if(SelectedItem)
        {
            itemSprite.sprite = Sprite.Create(SelectedItem.itemSprite, new(Vector2.zero, new(SelectedItem.itemSprite.width, SelectedItem.itemSprite.height)), Vector2.one / 2f);
            itemName.text = SelectedItem.name;
        }

        PlayerData = FindFirstObjectByType<PlayerManager>();
    }

    public void Sell()
    {
        sellButton.enabled = false;
        StartCoroutine(SellRequest());
    }

    public void ChangeItemQuantity(int delta)
    {
        if (quantityField.text == "1" && delta == 10)
        {
            quantityField.text = Mathf.Min(PlayerData.Items[SelectedItem], 10).ToString();
            return;
        }

        quantityField.text = Mathf.Min(PlayerData.Items[SelectedItem], Mathf.Max(1, int.Parse(quantityField.text) + delta)).ToString();
    }

    public void ChangeItemPrice(int delta)
    {
        if(priceField.text == "1" && delta == 10)
        {
            priceField.text = "10";
            return;
        }
        
        if(priceField.text == "1" && delta == 100)
        {
            priceField.text = "100";
            return;
        }

        priceField.text = Mathf.Min(int.MaxValue, Mathf.Max(1, int.Parse(priceField.text) + delta)).ToString();
    }

    IEnumerator SellRequest()
    {
        List<IMultipartFormSection> form = new();
        form.Add(new MultipartFormDataSection("sellerID", PlayerData.PlayerID.ToString()));
        form.Add(new MultipartFormDataSection("item_id", SelectedItem.itemID));
        form.Add(new MultipartFormDataSection("quantity", quantityField.text));
        form.Add(new MultipartFormDataSection("price", priceField.text));

        //TODO : Make sure the request values don't exceed player's inventory quantities

        using (UnityWebRequest webRequest = UnityWebRequest.Post(url, form))
        {
            yield return webRequest.SendWebRequest();

            if (webRequest.result != UnityWebRequest.Result.Success)
            {
                Debug.Log(webRequest.error);
                errorMessage.text = "Error";
            }
            else
            {
                Debug.Log(webRequest.downloadHandler.text);
                PlayerData.RemoveItem(SelectedItem, int.Parse(quantityField.text));
                GetComponent<InterfaceLink>().OpenInterface();
            }

            sellButton.enabled = true;
        }
    }
}
