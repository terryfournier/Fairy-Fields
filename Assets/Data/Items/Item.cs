using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Items/Item")]
public class Item : ScriptableObject
{
    [Header("Item Info")]
    public string itemID;
    public string itemName;

    public Texture2D itemSprite;

    public ItemType itemType = ItemType.Resource;

    [Header("Dragonscale Item Economy")]
    [Tooltip("The base value of the item when bought in temporary shop. Set to -1 if the item shouldn't be buyable.")]
    public int buyValue = -1;

    [Tooltip("The base value of the item when sold in temporary shop. Set to -1 if the item shouldn't be sellable.")]
    public int sellValue = -1;

    [Header("Perlinpinpin Item Economy")]
    [Tooltip("The base value of the item when bought in permanent shop. Set to -1 if the item shouldn't be buyable.")]
    public int buyValuePerlinpinpin = -1;

    [Tooltip("The base value of the item when sold in permanent shop. Set to -1 if the item shouldn't be sellable.")]
    public int sellValuePerlinpinpin = -1;
}

public enum ItemType
{
    Resource,
    Seed,
    Craftable
}
