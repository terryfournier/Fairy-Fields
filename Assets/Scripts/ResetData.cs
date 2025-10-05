using Unity.VisualScripting;
using UnityEngine;

public class ResetData : MonoBehaviour
{
    private void Awake()
    {
        if (PlayerPrefs.GetInt("ResetData", 0) >= 1)
        {
            PlayerPrefs.DeleteAll();
        }
    }
}
