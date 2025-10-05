using UnityEngine;
using UnityEngine.UI;

public class SpriteAlphaFlashing : MonoBehaviour
{
    Image img;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        img = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        img.color = new Color(1f, 1f, 1f, (Mathf.Sin(Time.time * 4.0f) + 1.0f) / 2.0f);
    }
}
