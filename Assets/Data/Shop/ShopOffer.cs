using UnityEngine;

[CreateAssetMenu(fileName = "ShopOffer", menuName = "Scriptable Objects/ShopOffer")]
public class ShopOffer : ScriptableObject
{
    public Item item;
    public int quantity;
    public bool isDragonScale;
}
