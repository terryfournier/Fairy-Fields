using TMPro;
using UnityEngine;

public class AddSeedTestButton : MonoBehaviour
{
    [SerializeField] private Item seedItem;

    public void addItem()
    {
        PlayerManager.instance.AddItems(seedItem, 1);
    }
}
