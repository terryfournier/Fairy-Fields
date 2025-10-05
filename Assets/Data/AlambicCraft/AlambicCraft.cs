using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AlambicCraft", menuName = "Scriptable Objects/AlambicCraft")]
public class AlambicCraft : ScriptableObject
{
    public string craftName;
    public Item itemCrafted;
    public int alambicLevel;
    public int craftDuration;
    public Sprite uiSprite;
    public List<Item> itemUsed;
    public float xpWon;
}
