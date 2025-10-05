
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ShopOffersList", menuName = "Lists/ShopOffersList")]
public class ShopOffersList : ScriptableObject
{
    public List<ShopOffer> shopOfferList = new List<ShopOffer>();
}
