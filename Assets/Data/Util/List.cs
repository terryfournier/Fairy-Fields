using UnityEngine;
using System.Collections.Generic;
using JetBrains.Annotations;

[CreateAssetMenu(fileName = "List", menuName = "Lists/Item List")]
public class ItemList : ScriptableObject
{
    public List<Item> itemList;

    public Item SearchByID(string id)
    {
        foreach(var item in itemList)
            if(item.itemID == id) return item;

        return null;
    }
}
