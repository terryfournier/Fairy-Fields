using System.Collections.Generic;
using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public ItemList itemList;
    public Dictionary<Item, int> Items = new Dictionary<Item, int>();

    public int dragonScale = 15000;
    public int perlinpinpinPowder = 100;

    public int currentCapacity = 1500;

    void Start()
    {
        foreach(Item item in itemList.itemList)
        {
            Items.Add(item, Random.Range(0, 2) == 0 ? Random.Range(0, 50) : 0);
        }
    }

    public void AddItem(Item item, int amount)
    {
        if (Items.ContainsKey(item))
        {
            Items[item] += amount;
        }
        else
        {
            Items.Add(item, amount);
        }
    }

    public void RemoveItem(Item item, int amount)
    {
        if (Items.ContainsKey(item))
        {
            Items[item] -= amount;
            if (Items[item] <= 0)
            {
                Items.Remove(item);
            }
        }
    }

    public int GetItemAmount(Item item)
    {
        if (Items.ContainsKey(item))
        {
            return Items[item];
        }
        else
        {
            return 0;
        }
    }

    public void AddDragonScale(int amount)
    {
        dragonScale += amount;
    }

    public void RemoveDragonScale(int amount)
    {
        dragonScale -= amount;
    }

    public bool CanBuy(int amount)
    {
        return dragonScale >= amount;
    }
}
