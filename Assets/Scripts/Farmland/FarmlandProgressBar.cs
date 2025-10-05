using System;
using TMPro;
using UnityEngine;

public class FarmlandProgressBar : MonoBehaviour
{
    public Sprout sprout;
    public TMP_Text text;
    int nbPowder;

    private void Update()
    {
        TimeSpan timePass = DateTime.Now - sprout.startDateTime; 
        float remaining = (float)sprout.sprout.growthDuration - (float)timePass.TotalSeconds;
        nbPowder = (int)Math.Ceiling(remaining / 60f);
        text.SetText(nbPowder.ToString());
    }

    public void ButtonPress()
    {
        if (PlayerManager.instance.HavePlppp(nbPowder))
        {
            PlayerManager.instance.RemovePlppp(nbPowder);
            sprout.startDateTime = DateTime.MinValue;
            PlayerPrefs.SetString("FarmlandSproutStart" + sprout.farmland.id, sprout.startDateTime.Ticks.ToString());
        }
    }
}
