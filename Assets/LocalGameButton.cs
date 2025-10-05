using UnityEngine;
using UnityEngine.UI;

public class LocalGameButton : MonoBehaviour
{
    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() => FindFirstObjectByType<PlayerManager>().Local = true);
    }
}
