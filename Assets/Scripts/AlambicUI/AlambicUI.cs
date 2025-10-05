using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.UI;

public class AlambicUI : MonoBehaviour
{
    [SerializeField] private List<AlambicCraft> craftList;
    [SerializeField] private GameObject scrollViewContent;
    [SerializeField] private GameObject scrollViewCraftUI;

    [NonSerialized] public static int alambicId = 0;
    [NonSerialized] public static int level = 0;
    [NonSerialized] public bool isCraft = false;

    private CraftUI craftUISelected;

    private void Start()
    {
        Camera.main.GetComponent<CameraController>().Lock();

        GameObject newScrollViewCraftUI;
        for (int i = 0; i < craftList.Count; i++)
        {
            if (craftList[i].alambicLevel <= level)
            {
                newScrollViewCraftUI = Instantiate(scrollViewCraftUI);
                newScrollViewCraftUI.GetComponent<CraftUI>().alambicUI = GetComponent<AlambicUI>();
                newScrollViewCraftUI.GetComponent<CraftUI>().craft = craftList[i];
                newScrollViewCraftUI.GetComponent<Image>().sprite = craftList[i].uiSprite;
                newScrollViewCraftUI.transform.SetParent(scrollViewContent.transform);
            }
        }

        if (isCraft)
        {
            AudioManager.instance.PlayLoop("QOL_Brew_Loop");
        }
    }

    private void OnDestroy()
    {
        Camera.main.GetComponent<CameraController>().Unlock();
        AudioManager.instance.StopLoop("QOL_Brew_Loop");
    }

    public void SetCraftUISelected(CraftUI craftUI)
    {
        if (craftUISelected != null && craftUISelected != craftUI)
        {
            craftUISelected.Decline();
        }

        craftUISelected = craftUI;
    }

    public void PlayCraftingSound(bool play)
    {
        if (play)
        {
            AudioManager.instance.PlayLoop("QOL_Brew_Loop");
        }
        else
        {
            AudioManager.instance.StopLoop("QOL_Brew_Loop");
        }
    }
}
