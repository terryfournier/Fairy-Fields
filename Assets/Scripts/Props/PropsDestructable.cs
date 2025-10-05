using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class PropsDestructable : MonoBehaviour
{
    [SerializeField] Sprite texture;
    [SerializeField] Sprite oLtexture;
    SpriteRenderer spriteRenderer;

    private UIHook uihook;
    int price;
    bool timeToDestroy = false;
    string destructSound;
    string interactSound;
    public bool isDestroyed = false;
    public int propsID;

    public UIHook Uihook { get => uihook; set => uihook = value; }
    public int Price { get => price; set => price = value; }
    public string DestructSound { set => destructSound = value; }
    public string InteractSound { set => interactSound = value; }
    public Sprite Texture { set => texture = value; }
    public Sprite OLtexture { set => oLtexture = value; }

    private void Start()
    {
        uihook = GetComponent<UIHook>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = texture;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            OnMouseButtonDown();
        }


        if (isDestroyed)
        {
            DestroyProps();
        }

        if (timeToDestroy)
        {
            if (IsDestructable())
            {
                PlayerManager.instance.RemoveDragonScale(price);
                DestroyProps();
                AudioManager.instance.PlaySound(destructSound);
            }

            timeToDestroy = false;
        }
    }

    public bool IsDestructable()
    {
        return PlayerManager.instance.DragonScale >= price;
    }

    public void tryDestroy()
    {
        timeToDestroy = true;
    }

    private void DestroyProps()
    {
        uihook.UnhookUIElement();
        spriteRenderer.sprite = null;
        gameObject.tag = "Untagged";
        isDestroyed = true;
        PlayerPrefs.SetInt("IsDestroyed" + propsID, isDestroyed ? 1 : 0);
        Destroy(this);
    }

    private void OnMouseButtonDown()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (!EventSystem.current.IsPointerOverGameObject() && GetComponent<BoxCollider2D>().OverlapPoint(mousePos))
        {
            GameObject go = uihook.HookUIElement();
            go.transform.position = Input.mousePosition;
            go.GetComponent<PropsUI>().SetInfo(this);
            spriteRenderer.sprite = oLtexture;

            AudioManager.instance.PlayRandomFromGategory(interactSound);
        }
    }

    private void OnMouseExit()
    {
        uihook.UnhookUIElement();
        spriteRenderer.sprite = texture;
    }
}
