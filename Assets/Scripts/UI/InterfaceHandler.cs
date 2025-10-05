using UnityEngine;

public class InterfaceHandler : MonoBehaviour
{
    private GameObject attachedGameObject;

    [SerializeField] private GameObject interfaceHolder;

    public void AttachInterface(GameObject gameObject)
    {
        AttachInterface(gameObject, false);
    }

    public void AttachInterface(GameObject gameObject, bool instanciate)
    {
        Detach();

        GameObject go = instanciate ? Instantiate(gameObject) : gameObject;
        go.transform.SetParent(interfaceHolder.transform, false);

        attachedGameObject = go;

        interfaceHolder.SetActive(true);

        Camera.main.GetComponent<CameraController>().Lock();
    }

    public void Detach()
    {
        if (attachedGameObject != null)
        {
            Destroy(attachedGameObject);
        }

        interfaceHolder.SetActive(false);
        Camera.main.GetComponent<CameraController>().Unlock();
    }
}
