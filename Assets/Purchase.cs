using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Purchase : MonoBehaviour
{
    [SerializeField] GameObject spinner;
    [SerializeField] GameObject success;
    [SerializeField] GameObject fail;

    public delegate void PurchaseDelegate();

    public PurchaseDelegate purchaseDelegate;

    private void Start()
    {
        spinner.SetActive(true);
        success.SetActive(false);
        fail.SetActive(false);

        StartCoroutine(Processing(Random.Range(10, 50) / 10f));
    }

    IEnumerator Processing(float time)
    {
        yield return new WaitForSeconds(time);
        spinner.SetActive(false);

        if(Random.Range(0, 2) == 0)
        {
            fail.SetActive(true);
        }
        else
        {
            success.SetActive(true);
            purchaseDelegate?.Invoke();
        }

        yield return StartCoroutine(HideAfter(1.5f));
    }

    IEnumerator HideAfter(float time)
    {
        yield return new WaitForSeconds(time);
        Destroy(gameObject);
    }
}
