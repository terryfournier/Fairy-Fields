using UnityEngine;

public class ClickTest : MonoBehaviour
{
    [SerializeField] private UIHook uiHook;
    [SerializeField] private Camera mainCamera;

    void Update()
    {
        if(Input.GetButtonDown("Fire1"))
        {
            GameObject go = uiHook.HookUIElement();
            go.transform.position = Input.mousePosition;
        }
    }
}
