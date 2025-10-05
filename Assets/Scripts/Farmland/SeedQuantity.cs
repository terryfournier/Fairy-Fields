using TMPro;
using UnityEngine;

public class SeedQuantity : MonoBehaviour
{
    [SerializeField] private Item seedItem;

    private void Start()
    {
        TMP_Text text = GetComponent<TMP_Text>();

        text.SetText(PlayerManager.instance.GetItemAmount(seedItem).ToString());
    }
}
