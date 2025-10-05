using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIImageAnimator : MonoBehaviour
{
    [SerializeField] public List<Sprite> sprites;
    [SerializeField] float timePerSprite = 0.25f;

    [SerializeField] bool loop;
    [SerializeField] bool destroyWhenDone;

    private int currentIndex = 0;
    private float timer = 0f;

    private Image image;

    private void Awake()
    {
        image = GetComponent<Image>();
    }

    private void Update()
    {
        timer += Time.deltaTime;

        while(timer >= timePerSprite)
        {
            currentIndex++;
            timer -= timePerSprite;
        }

        if(currentIndex >= sprites.Count)
        {
            if(destroyWhenDone) Destroy(gameObject);
            if (loop) currentIndex = 0;
        }

        image.sprite = sprites[currentIndex];
    }
}
