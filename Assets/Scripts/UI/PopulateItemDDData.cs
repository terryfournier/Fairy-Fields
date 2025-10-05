using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PopulateItemDDData : MonoBehaviour
{
    [SerializeField] private GameObject itemSprite;
    [SerializeField] private GameObject itemName;

    public Item item;

    private void Start()
    {
        itemSprite.GetComponent<Image>().sprite = Sprite.Create(item.itemSprite, new Rect(Vector2.zero, new Vector2(item.itemSprite.width, item.itemSprite.height)), Vector2.one / 2f);
        itemName.GetComponent<TMP_Text>().text = item.itemName;
    }
}
