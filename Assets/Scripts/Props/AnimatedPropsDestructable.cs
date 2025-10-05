using UnityEngine;
using UnityEngine.EventSystems;

public class AnimatedPropsDestructable : MonoBehaviour
{
    [SerializeField] RuntimeAnimatorController anim;
    [SerializeField] RuntimeAnimatorController oLAnim;
    Animator animator;
    SpriteRenderer spriteRenderer;

    private UIHook uihook;
    int price = 200;
    bool timeToDestroy = false;
    string destructSound;
    string interactSound;
    public bool isDestroyed = false;
    public int propsID;

    public UIHook Uihook { get => uihook; set => uihook = value; }
    public int Price { get => price; set => price = value; }
    public string DestructSound { set => destructSound = value; }
    public string InteractSound { set => interactSound = value; }
    public RuntimeAnimatorController Anim { set => anim = value; }
    public RuntimeAnimatorController OLAnim { set => oLAnim = value; }

    private void Start()
    {
        uihook = GetComponent<UIHook>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator.runtimeAnimatorController = anim;

    }

    private void Update()
    {
        if(Input.GetMouseButtonDown(0))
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
                AudioManager.instance.PlaySound(destructSound);
                DestroyProps();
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
        animator.runtimeAnimatorController = null;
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
            Vector3 originalPos = Input.mousePosition;
            go.transform.position = originalPos;
            go.GetComponent<AnimatedPropsUI>().SetInfo(this);
            animator.runtimeAnimatorController = oLAnim;

            AudioManager.instance.PlayRandomFromGategory(interactSound);
        }
    }

    private void OnMouseExit()
    {
        uihook.UnhookUIElement();
        animator.runtimeAnimatorController = anim;
    }
}
