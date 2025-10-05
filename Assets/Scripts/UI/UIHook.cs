using UnityEngine;

public class UIHook : MonoBehaviour
{
    [SerializeField] protected UIHandler uiHandler;
    public GameObject uiElement;

    public GameObject currentHookedUIElement { get; protected set; }

    void Start()
    {
        if(uiHandler == null)
        {
            uiHandler = FindFirstObjectByType<UIHandler>();
        }
    }

    public GameObject HookUIElement(bool instanciate)
    {
        if(currentHookedUIElement != null)
        {
            uiHandler.UnhookUIElement(currentHookedUIElement);
        }

        currentHookedUIElement = uiHandler.HookUIElement(uiElement, instanciate);

        return currentHookedUIElement;
    }

    public GameObject HookUIElement()
    {
        return HookUIElement(true);
    }

    public void UnhookUIElement()
    {
        if (currentHookedUIElement != null)
        {
            uiHandler.UnhookUIElement(currentHookedUIElement);
            currentHookedUIElement = null;
        }
    }
}
