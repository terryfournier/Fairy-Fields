using UnityEngine;

public class InterfaceLink : MonoBehaviour
{
    [SerializeField] protected InterfaceHandler interfaceHandler;
    [SerializeField] public GameObject interfacePrefab;
    [SerializeField] public bool instanciate = true;

    void Awake()
    {
        if(interfaceHandler == null)
        {
            interfaceHandler = FindFirstObjectByType<InterfaceHandler>();
        }
    }

    virtual public void OpenInterface()
    {
        if (interfaceHandler == null)
        {
            interfaceHandler = FindFirstObjectByType<InterfaceHandler>();
        }

        interfaceHandler.AttachInterface(interfacePrefab, instanciate);
    }

    virtual public void CloseInterface()
    {
        if (interfaceHandler == null)
        {
            interfaceHandler = FindFirstObjectByType<InterfaceHandler>();
        }

        interfaceHandler.Detach();
    }
}
