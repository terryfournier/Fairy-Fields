using TMPro;
using UnityEngine;

public class DragonScaleManager : MonoBehaviour
{
    [SerializeField] TMP_Text DragonScaleText;

    // Update is called once per frame
    void Update()
    {
        DragonScaleText.text = PlayerManager.instance.DragonScale.ToString();
    }
}
