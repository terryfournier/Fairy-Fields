using UnityEngine;

public class UIHandler : MonoBehaviour
{
    [SerializeField] private GameObject uiPanel;

    public GameObject HookUIElement(GameObject uiElement)
    {
        return HookUIElement(uiElement, false);
    }

    public GameObject HookUIElement(GameObject uiElement, bool instantiate)
    {
        GameObject go = instantiate ? Instantiate(uiElement) : uiElement;
        go.transform.SetParent(uiPanel.transform);
        return go;
    }

    public void UnhookUIElement(GameObject uiElement)
    {
        Destroy(uiElement);
    }
}
