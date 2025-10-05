using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(GridLayoutGroup))] // Makes sure the GameObject has a GridLayoutGroup component
public class FillBuildingsList : MonoBehaviour
{
    [Header("Scriptable Objects")]
    public List<Building> scriptableObjects; //Holds all the Building scriptable objects that are buyable

    [Header("Textures")]
    public Texture2D slotBackground; // The background of the building slot
    public Texture2D coinTexture; // The texture of the coin

    [Header("Settings")]
    public GameObject viewportContent; // The content of the viewport, where the buyable buildings will be placed

    void Start()
    {
        foreach(Building building in scriptableObjects)
        {
            //TODO : Check if the player is high level enough to buy the building
            CreateBuyItem(viewportContent, building);
        }
    }

    private GameObject CreateBuyItem(GameObject parent, Building building)
    {
        // Create the initial GameObject, basically renders the background and is the parent for all the textures rendered in it
        GameObject buyItem = new GameObject(building.name + " buy zone");

        buyItem.transform.parent = parent.transform;
        buyItem.transform.localScale = Vector3.one;
        buyItem.transform.localPosition = Vector3.zero;

        CreateImage(buyItem, slotBackground);

        // Create the icon and center it
        GameObject itemIcon = new GameObject(building.name + " icon");

        itemIcon.transform.parent = buyItem.transform;
        itemIcon.transform.localScale = Vector3.one;
        itemIcon.transform.localPosition = Vector3.zero;

        // Create the pricing GameObject and place it in the bottom left corner
        GameObject pricing = new GameObject(building.name + " princing");

        pricing.transform.parent = buyItem.transform;
        pricing.transform.localScale = Vector3.one;
        pricing.transform.localPosition = new Vector3(110, -100, 0);

        // Create the coin sprite
        GameObject coin = new GameObject(building.name + " coin");

        coin.transform.parent = pricing.transform;
        coin.transform.localScale = Vector3.one;
        coin.transform.localPosition = Vector3.zero;

        CreateImage(coin, coinTexture);

        // Create the text that shows the cost of the building
        GameObject costText = new GameObject(building.name + " cost");

        TextMeshProUGUI text = costText.AddComponent<TextMeshProUGUI>();

        text.text = building.cost.ToString();
        text.fontSize = 50;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.Right;

        costText.transform.SetParent(pricing.transform, false);
        costText.transform.localScale = Vector3.one;
        costText.transform.localPosition = new Vector3(-140, 0, 0);

        return buyItem;
    }

    private Image CreateImage(GameObject go, Texture2D texture)
    {
        Image image = go.AddComponent<Image>();
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
        image.sprite = sprite;
        return image;
    }
}
