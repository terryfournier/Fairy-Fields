using UnityEngine;
using UnityEngine.UI;

public class PurchaseValue : MonoBehaviour
{
    [SerializeField] bool dragonScale = true;
    [SerializeField] int howmany = 500;

    [SerializeField] Button button;

    [SerializeField] GameObject purchasePrefab;

    [SerializeField] Transform bottomLayer;

    private Purchase purchase;
    private PlayerManager playerManager;

    private void Start()
    {
        playerManager = FindFirstObjectByType<PlayerManager>();

        button.onClick.AddListener(() =>
        {
            purchase = Instantiate(purchasePrefab, bottomLayer).GetComponent<Purchase>();
            purchase.purchaseDelegate += () =>
            {
                if (dragonScale)
                {
                    playerManager.AddDragonScale(howmany);
                }
                else
                {
                    playerManager.Addplppp(howmany);
                }
            };
        });
    }
}
