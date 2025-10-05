using TMPro;
using UnityEngine;

public class MagicPowderManager : MonoBehaviour
{
    [SerializeField] TMP_Text MagicPowderText;

    // Update is called once per frame
    void Update()
    {
        MagicPowderText.text = PlayerManager.instance.MagicPowder.ToString();
        
    }
}