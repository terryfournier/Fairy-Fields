using Unity.VisualScripting;
using UnityEngine;

public class Tile : MonoBehaviour
{
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] GameObject highlight;

    public bool highlightColor;

    public Camera cam;
    // [SerializeField] Camera cam;

    private BoxCollider2D box;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        highlightColor = false;
        highlight.SetActive(highlightColor);
    }

    void Update()
    {
        float camWidth = cam.orthographicSize * cam.aspect;
        float camHeight = cam.orthographicSize;

        if (this.transform.position.x > cam.transform.position.x - camWidth || this.transform.position.x < cam.transform.position.x + camWidth
            || this.transform.position.y > cam.transform.position.x - camHeight || this.transform.position.y < cam.transform.position.y + camHeight)
        {
            this.spriteRenderer.enabled = true;
        }
        else
        {
            this.spriteRenderer.enabled = false;
        }
    }

    private void OnMouseEnter()
    {
        highlightColor = true;
        highlight.SetActive(highlightColor);
    }

    private void OnMouseExit()
    {
        highlightColor = false;
        highlight.SetActive(highlightColor);
    }
}
