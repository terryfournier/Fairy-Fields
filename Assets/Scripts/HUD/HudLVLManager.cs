using TMPro;
using UnityEngine;

public class HudLVLManager : MonoBehaviour
{
    [SerializeField] private TMP_Text textLvl;

    // Update is called once per frame
    void Update()
    {
        textLvl.text = PlayerManager.instance.PlayerLevel.ToString();
    }
}
