using UnityEngine;

public class Cariole : MonoBehaviour
{
    private InterfaceLink itLink;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        itLink = GetComponent<InterfaceLink>();
    }

    private void OnMouseEnter()
    {
        itLink.OpenInterface();
    }
}
