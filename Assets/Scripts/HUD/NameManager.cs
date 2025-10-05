using TMPro;
using UnityEngine;

public class NameManager : MonoBehaviour
{
    [SerializeField] TMP_Text usersName;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Update()
    {
        usersName.text = PlayerManager.instance.PlayerName;
    }
}
