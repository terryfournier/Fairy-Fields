using UnityEngine;

public class PlayClickButtonSound : MonoBehaviour
{
    public void Play()
    {
        AudioManager.instance.PlaySound("QOL_UI_Click");
    }
}
