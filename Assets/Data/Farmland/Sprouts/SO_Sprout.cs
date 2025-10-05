using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SO_Sprout", menuName = "Scriptable Objects/SO_Sprout")]
public class SO_Sprout : ScriptableObject
{
    public string sproutName;
    public float growthDuration;
    public float xpWon;
    public List<Item> drops;
    public List<Sprite> dropSprites;
    public RuntimeAnimatorController animatorController;
}
