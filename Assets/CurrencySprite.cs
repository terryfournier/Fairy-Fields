using UnityEngine;
using UnityEngine.UI;

public class CurrencySprite : MonoBehaviour
{
    [SerializeField] Sprite dragonScaleImage;
    [SerializeField] Sprite perlinpinpinImage;

    [SerializeField] Image currencyImage;

    public bool IsDragonScale { get; set; } = true;

    public void UpdateCurrencySprite()
    {
        if (IsDragonScale) currencyImage.sprite = dragonScaleImage;
        else currencyImage.sprite = perlinpinpinImage;
    }
}
