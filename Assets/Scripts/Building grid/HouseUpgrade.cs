using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.PlayerLoop;

public class HouseUpgrade : Buildings
{
    public GameObject upgrade;

    public Sprite[] houseSpritesUpgrade1;
    public Sprite[] houseSpritesUpgrade2;

    public Sprite[] houseLight;
    public Sprite[] houseLight2;
    public Sprite[] HouseLight3;

    public Sprite[] tempSprites;

    private BoxCollider2D boxCollider2D;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        level = 1;
        cost[0] = 50;
        cost[1] = 10000;
        cost[2] = 100000;

        if (PlayerPrefs.HasKey("Building Manager " + (posInGrid.x) + (posInGrid.y) + " id"))
        {
            PlayerManager.instance.nbBuilding[(int)buildingIndex.HOUSE] += 1;
        }

        buildId = PlayerManager.instance.nbBuilding[(int)buildingIndex.HOUSE];

        buildId = PlayerPrefs.GetInt("Building Manager " + (posInGrid.x) + (posInGrid.y) + " id", buildId);
        level = PlayerPrefs.GetInt("Building Manager " + (posInGrid.x) + (posInGrid.y) + " level", level);

        boxCollider2D = GetComponent<BoxCollider2D>();

    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            MouseButtonDown();
        }
    }

    private void MouseButtonDown()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (EventSystem.current.IsPointerOverGameObject() || !boxCollider2D.OverlapPoint(mousePos))
        {
            return;
        }

        UIHook hook = GetComponent<UIHook>();
        upgrade.GetComponent<UpgradeButton>().building = this;
        upgrade.GetComponentInChildren<TMP_Text>().SetText(cost[level].ToString());
        hook.uiElement = upgrade;

        switch (level)
        {
            case 1:
                int childCount = this.transform.childCount;

                tempSprites = new Sprite[childCount];

                for (int i = 0; i < childCount; i++)
                {
                    var child = this.transform.GetChild(i);

                    tempSprites[i] = child.GetComponent<SpriteRenderer>().sprite;

                    child.GetComponent<SpriteRenderer>().sprite = houseLight[i];
                }
                break;
            case 2:
                childCount = this.transform.childCount;

                tempSprites = new Sprite[childCount];

                for (int i = 0; i < childCount; i++)
                {
                    var child = this.transform.GetChild(i);

                    tempSprites[i] = child.GetComponent<SpriteRenderer>().sprite;

                    child.GetComponent<SpriteRenderer>().sprite = houseLight2[i];
                }

                break;
            case 3:
                childCount = this.transform.childCount;

                tempSprites = new Sprite[childCount];

                for (int i = 0; i < childCount; i++)
                {
                    var child = this.transform.GetChild(i);

                    tempSprites[i] = child.GetComponent<SpriteRenderer>().sprite;

                    child.GetComponent<SpriteRenderer>().sprite = HouseLight3[i];
                }
                break;
            default:
                Debug.Log("BAD LEVEL UPGRADE IN HOUSE UPGRADE");
                break;

        }

        if (level != 3)
        {
            //hook.transform.position = transform.position;
            var go = hook.HookUIElement();
            go.transform.position = Input.mousePosition;
        }
    }

    public override void Upgrade()
    {
        if (level < 3)
        {
            AudioManager.instance.PlaySound("QOL_Gameplay_Upgrade");
        }

        switch (level)
        {
            case 1:
                if (PlayerManager.instance.DragonScale >= cost[level])
                {
                    PlayerManager.instance.DragonScale -= cost[level];
                    level++;

                    int childCount = this.transform.childCount;
                    if (tempSprites != null)
                    {
                        for (int i = 0; i < childCount; i++)
                        {
                            var child = this.transform.GetChild(i);

                            child.GetComponent<SpriteRenderer>().sprite = houseSpritesUpgrade1[i];


                            tempSprites[i] = houseSpritesUpgrade1[i];
                        }
                    }

                    PlayerManager.instance.nbBuilding[(int)buildingIndex.HOUSE] += 1;

                    Camera.main.GetComponent<CameraController>().ScaleIndex(level);
                }
                break;
            case 2:
                if (PlayerManager.instance.DragonScale >= cost[level])
                {
                    PlayerManager.instance.DragonScale -= cost[level];
                    level++;

                    int childCount = this.transform.childCount;

                    for (int i = 0; i < childCount; i++)
                    {
                        var child = this.transform.GetChild(i);

                        child.GetComponent<SpriteRenderer>().sprite = houseSpritesUpgrade2[i];

                        tempSprites[i] = houseSpritesUpgrade2[i];
                    }

                    PlayerManager.instance.nbBuilding[(int)buildingIndex.HOUSE] += 1;

                    Camera.main.GetComponent<CameraController>().ScaleIndex(level);
                }
                break;
            default:
                Debug.Log("BAD LEVEL UPGRADE IN HOUSE UPGRADE");
                break;
        }

        UIHook hook = GetComponent<UIHook>();
        hook.UnhookUIElement();
    }

    public void ReloadUpgrade()
    {
        switch (level)
        {
            case 2:

                int childCount = this.transform.childCount;

                for (int i = 0; i < childCount; i++)
                {
                    var child = this.transform.GetChild(i);

                    child.GetComponent<SpriteRenderer>().sprite = houseSpritesUpgrade1[i];
                }

                Camera.main.GetComponent<CameraController>().ScaleIndex(level);


                break;
            case 3:
                childCount = this.transform.childCount;

                for (int i = 0; i < childCount; i++)
                {
                    var child = this.transform.GetChild(i);

                    child.GetComponent<SpriteRenderer>().sprite = houseSpritesUpgrade2[i];
                }

                Camera.main.GetComponent<CameraController>().ScaleIndex(level);

                break;
            default:
                Debug.Log("BAD LEVEL UPGRADE IN HOUSE UPGRADE");
                break;
        }
    }

    private void OnMouseExit()
    {
        int childCount = this.transform.childCount;

        if (tempSprites != null)
        {
            for (int i = 0; i < childCount; i++)
            {
                var child = this.transform.GetChild(i);

                child.GetComponent<SpriteRenderer>().sprite = tempSprites[i];
            }

        }

        UIHook hook = GetComponent<UIHook>();
        hook.UnhookUIElement();
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.SetInt("Building Manager " + posInGrid.x + posInGrid.y + " level", level);
        PlayerPrefs.SetInt("Building Manager " + posInGrid.x + posInGrid.y + " id", buildId);
        PlayerPrefs.Save();
    }

    private void OnApplicationFocus(bool focus)
    {
        PlayerPrefs.SetInt("Building Manager " + posInGrid.x + posInGrid.y + " level", level);
        PlayerPrefs.SetInt("Building Manager " + posInGrid.x + posInGrid.y + " id", buildId);
        PlayerPrefs.Save();
    }
}
