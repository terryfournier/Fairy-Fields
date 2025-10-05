using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Building", menuName = "Scriptable Objects/Building")]
public class Building : ScriptableObject
{
    public string displayName;
    public List<Sprite> buildMenuAnimationSprites;
    public int cost;
    public int level;
    public int maxQuantity;
    public building enumValue;
    public bool placeOnce = true;
}
