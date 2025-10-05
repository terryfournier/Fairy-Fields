using UnityEngine;

public class SoundButtonManager : MonoBehaviour
{
    [SerializeField] GameObject SoundButton;

    private void Start()
    {
        SoundButton.SetActive(PlayerManager.instance.IsSoundMute);
    }

    public void ToogleSoundMuted()
    {
        AudioManager.instance.SwitchMute();
        SoundButton.SetActive(PlayerManager.instance.IsSoundMute);
    }
}
