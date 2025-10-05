using UnityEngine;
using System.Collections.Generic;
using JetBrains.Annotations;


[CreateAssetMenu(fileName = "List", menuName = "Lists/Building List")]
public class BuildingList : ScriptableObject
{
    public List<Building> buildingList;
    public Building SearchByType(building _type)
    {
        foreach (var building in buildingList)
            if (building.enumValue == _type) return building;

        return null;
    }
}