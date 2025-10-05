using UnityEngine;

public class Farmland : MonoBehaviour
{
    [SerializeField] public int id = 0;
    [SerializeField] Land land;
    [SerializeField] Sprout sprout;
    [SerializeField] SpriteRenderer maskRenderer;
    [SerializeField] MaskList maskList;

    public Vector2 gridPos;

    public int maskId = 0;
    public int sortingNumber = 0;

    private void Start()
    {
        land.farmland = this;
        sprout.farmland = this;
        sprout.LoadSaveData();
        

        FarmlandPlayerController.FarmlandPosition.Add(gridPos, this);

        Vector2 pos = gridPos;

        if (FarmlandPlayerController.FarmlandPosition.TryGetValue(pos + new Vector2(0, -1), out Farmland farmland))
        {
            maskId += 1;
            farmland.maskId += 4;
            farmland.UpdateMastk();
        }

        if (FarmlandPlayerController.FarmlandPosition.TryGetValue(pos + new Vector2(1, 0), out Farmland farmland2))
        {
            maskId += 2;
            farmland2.maskId += 8;
            farmland2.UpdateMastk();
        }

        if (FarmlandPlayerController.FarmlandPosition.TryGetValue(pos + new Vector2(0, 1), out Farmland farmland3))
        {
            maskId += 4;
            farmland3.maskId += 1;
            farmland3.UpdateMastk();
        }

        if (FarmlandPlayerController.FarmlandPosition.TryGetValue(pos + new Vector2(-1, 0), out Farmland farmland4))
        {
            maskId += 8;
            farmland4.maskId += 2;
            farmland4.UpdateMastk();
        }

        UpdateMastk();
    }

    public void UpdateMastk()
    {
        if (maskId >= maskList.masks.Length)
        {
            maskRenderer.sprite = null;
        }
        else
        {
            maskRenderer.sprite = maskList.masks[maskId];
        }
    }
}
