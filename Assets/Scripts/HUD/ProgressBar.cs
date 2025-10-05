using UnityEngine;
using UnityEngine.UI;

public class ProgressBar : MonoBehaviour
{
    private Image progressBarImage; 
    private Image backgroundImage;

    void Start()
    {
        Image[] images = GetComponentsInChildren<Image>();
        backgroundImage = images[0];
        progressBarImage = images[1];
    }

    void Update()
    {

    }
}
