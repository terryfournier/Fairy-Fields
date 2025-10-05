using System;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;

public enum building
{
    ALAMBIC = 0,
    HOUSE = 1,
    SILO = 2,
    STORAGE = 3,
    FIELD = 4,
};

public class buildmode : MonoBehaviour
{
    public bool isBuilding;

    public building wantedBuilding = building.FIELD;

    [SerializeField] GameObject grid;

    [SerializeField] GridManager gridManager;
    [SerializeField] UIHook UIHook;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isBuilding = false;
    }

    public void EnableBuildingMod()
    {
        isBuilding = true;
        GameObject gameObject = UIHook.HookUIElement();
        gameObject.GetComponent<DisableBuildingMod>().buildmode = this;
        gameObject.transform.position = new Vector3(Screen.width - 50, Screen.height - 500, 0);
    }

    public void DisableBuildingMod()
    {
        isBuilding = false;
        UIHook.UnhookUIElement();
    }
}
