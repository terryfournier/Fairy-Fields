using TMPro;
using UnityEngine;

public class UpdatePlayerData : MonoBehaviour
{
    [SerializeField] TMP_Text dragonScaleText;
    [SerializeField] TMP_Text perlinpinpinText;
    [SerializeField] TMP_Text level;

    private PlayerManager playerManager;

    private void Awake()
    {
        playerManager = Object.FindFirstObjectByType<PlayerManager>();
    }

    private void Update()
    {
        if (playerManager != null)
        {
            if(dragonScaleText != null) dragonScaleText.text = playerManager.DragonScale.ToString();
            if (perlinpinpinText != null) perlinpinpinText.text = playerManager.MagicPowder.ToString();
            if (level != null) level.text = playerManager.PlayerLevel.ToString();
        }
    }
}
