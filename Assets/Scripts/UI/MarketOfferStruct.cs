using System;
using System.Text;
using UnityEngine;

[Serializable]
public class MarketOffer
{
    public int offerID;
    public string itemID;
    public int price;
    public int quantity;
    public bool isDragonScale = true;

    public MarketOffer(int offerID, string itemID, int quantity, int price)
    {
        this.offerID = offerID;
        this.itemID = itemID;
        this.quantity = quantity;
        this.price = price;
    }

    public override string ToString()
    {
        return "[Offer #" + offerID + "] Item: " + itemID + " (" + quantity + " for " + price + ")";
    }
}