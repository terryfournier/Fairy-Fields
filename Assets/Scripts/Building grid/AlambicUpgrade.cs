using UnityEngine;
using TMPro;
using System;
using UnityEngine.EventSystems;

public class AlambicUpgrade : Buildings
{
    public GameObject upgrade;
    public GameObject Inventory;
    public CraftList list;

    public Sprite[] alambicSpritesUpgrade1;
    public Sprite[] alambicSpritesUpgrade2;

    public Sprite[] alambicLight;
    public Sprite[] alambicLight2;
    public Sprite[] alambicLight3;

    public Sprite[] tempSprites;

    private BoxCollider2D boxCollider2D;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        level = 1;
        cost[0] = 50;
        cost[1] = 1250;
        cost[2] = 6250;

        this.GetComponent<SpriteRenderer>().enabled = false;

        if (!PlayerPrefs.HasKey("Building Manager " + (posInGrid.x) + (posInGrid.y) + " id"))
        {
            PlayerManager.instance.nbBuilding[(int)buildingIndex.ALAMBIC] += 1;
        }


        buildId = PlayerManager.instance.nbBuilding[(int)buildingIndex.ALAMBIC];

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

        string craftName = PlayerPrefs.GetString("alambicCraft" + buildId, "");

        if (craftName != "")
        {
            for (global::System.Int32 i = 0; i < list.craftList.Count; i++)
            {
                if (list.craftList[i].craftName == craftName)
                {
                    DateTime craftStartTime = new DateTime(long.Parse(PlayerPrefs.GetString("alambicCraftStart" + buildId)));
                    TimeSpan timePass = DateTime.Now - craftStartTime;
                    float progress = (float)(timePass).TotalSeconds / list.craftList[i].craftDuration;

                    if (progress > 1)
                    {
                        this.GetComponent<SpriteRenderer>().enabled = false;
                    }
                    if (progress < 1)
                    {
                        this.GetComponent<SpriteRenderer>().enabled = true;
                    }

                    break;
                }
            }
        }
    }

    private void MouseButtonDown()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (EventSystem.current.IsPointerOverGameObject() || !boxCollider2D.OverlapPoint(mousePos))
        {
            return;
        }

        UIHook[] hook = GetComponents<UIHook>();
        upgrade.GetComponent<UpgradeButton>().building = this;

        if (level != 3)
        {
            upgrade.GetComponentInChildren<TMP_Text>().SetText(cost[level].ToString());
        }

        hook[0].uiElement = upgrade;
        AlambicUI.alambicId = buildId;
        AlambicUI.level = level;

        hook[1].uiElement = Inventory;





        switch (level)
        {
            case 1:
                int childCount = this.transform.childCount;

                tempSprites = new Sprite[childCount];

                for (int i = 0; i < childCount; i++)
                {
                    var child = this.transform.GetChild(i);

                    tempSprites[i] = child.GetComponent<SpriteRenderer>().sprite;

                    SpriteRenderer spriteRenderer = child.GetComponent<SpriteRenderer>();
                    spriteRenderer.sprite = alambicLight[i];
                }

                break;
            case 2:
                childCount = this.transform.childCount;

                tempSprites = new Sprite[childCount];

                for (int i = 0; i < childCount; i++)
                {
                    var child = this.transform.GetChild(i);

                    tempSprites[i] = child.GetComponent<SpriteRenderer>().sprite;

                    child.GetComponent<SpriteRenderer>().sprite = alambicLight2[i];
                }

                break;
            case 3:
                childCount = this.transform.childCount;

                tempSprites = new Sprite[childCount];

                for (int i = 0; i < childCount; i++)
                {
                    var child = this.transform.GetChild(i);

                    tempSprites[i] = child.GetComponent<SpriteRenderer>().sprite;

                    child.GetComponent<SpriteRenderer>().sprite = alambicLight3[i];
                }
                break;
            default:
                break;

        }

        if (level != 3)
        {
            //hook.transform.position = transform.position;
            var go = hook[0].HookUIElement();
            go.transform.position = Input.mousePosition;
        }





        Debug.LogWarning("HERE");
        var go2 = hook[1].HookUIElement();
        go2.transform.position = Input.mousePosition + new Vector3(150, 150, 0);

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

                    for (int i = 0; i < childCount; i++)
                    {
                        var child = this.transform.GetChild(i);

                        child.GetComponent<SpriteRenderer>().sprite = alambicSpritesUpgrade1[i];

                        tempSprites[i] = alambicSpritesUpgrade1[i];
                    }

                    PlayerManager.instance.nbBuilding[(int)buildingIndex.ALAMBIC] += 1;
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

                        child.GetComponent<SpriteRenderer>().sprite = alambicSpritesUpgrade2[i];

                        tempSprites[i] = alambicSpritesUpgrade2[i];
                    }

                    PlayerManager.instance.nbBuilding[(int)buildingIndex.ALAMBIC] += 1;
                }
                break;
            default:
                break;
        }

        UIHook[] hook = GetComponents<UIHook>();
        hook[0].UnhookUIElement();
        hook[1].UnhookUIElement();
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

                    child.GetComponent<SpriteRenderer>().sprite = alambicSpritesUpgrade1[i];
                }

                break;
            case 3:

                childCount = this.transform.childCount;

                for (int i = 0; i < childCount; i++)
                {
                    var child = this.transform.GetChild(i);


                    child.GetComponent<SpriteRenderer>().sprite = alambicSpritesUpgrade2[i];

                }

                break;
            default:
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

                //tempSprites[i] = child.GetComponent<SpriteRenderer>().sprite;

                child.GetComponent<SpriteRenderer>().sprite = tempSprites[i];
            }
        }

        UIHook[] hook = GetComponents<UIHook>();
        hook[0].UnhookUIElement();
        hook[1].UnhookUIElement();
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
