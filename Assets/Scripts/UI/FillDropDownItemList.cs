using UnityEngine;
using UnityEngine.UI;

public class FillDropDownItemList : MonoBehaviour
{
    [SerializeField] private PlayerData playerData;
    [SerializeField] private GameObject dropDownItemPrefab;
    void Start()
    {
        foreach (var item in playerData.Items.Keys)
        {
            if (playerData.Items[item] > 0)
            {
                GameObject go = Instantiate(dropDownItemPrefab);
                go.GetComponent<PopulateItemDDData>().item = item;
            }
        }
    }
}
