using NUnit.Framework;
using System;
using UnityEngine;
using UnityEngine.EventSystems;


public class BuildTile : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    [SerializeField] GameObject highlight;

    public SpriteContainer spriteContainer;

    [SerializeReference] public buildmode script;

    public Camera cam;

    public bool isCollide;

    public GameObject gridContainer;

    public Vector2 pos;
    public BuildGridManager gridRef;

    private static int nbField;


    public GameObject upgradeButton;
    public GameObject AlambicUpgradeButton;

    public GameObject fieldPrefab;

    [SerializeField] CraftList list;

    [SerializeField] Sprite[] siloSpritesUpgrade1;
    [SerializeField] Sprite[] siloSpritesUpgrade2;

    [SerializeField] Sprite[] alambicSpritesUpgrade1;
    [SerializeField] Sprite[] alambicSpritesUpgrade2;

    [SerializeField] Sprite[] HouseSpritesUpgrade1;
    [SerializeField] Sprite[] HouseSpritesUpgrade2;

    [SerializeField] Sprite[] StorageSpritesUpgrade1;
    [SerializeField] Sprite[] StorageSpritesUpgrade2;

    [SerializeField] Sprite[] siloLight;
    [SerializeField] Sprite[] siloLight1;
    [SerializeField] Sprite[] siloLight2;

    [SerializeField] Sprite[] alambicLight;
    [SerializeField] Sprite[] alambicLight1;
    [SerializeField] Sprite[] alambicLight2;

    [SerializeField] Sprite[] HouseLight;
    [SerializeField] Sprite[] HouseLight1;
    [SerializeField] Sprite[] HouseLight2;

    [SerializeField] Sprite[] StorageLight;
    [SerializeField] Sprite[] StorageLight1;
    [SerializeField] Sprite[] StorageLight2;

    [SerializeField] RuntimeAnimatorController bubbleAnimation;

    [SerializeField] public BuildingList BuildingList;

    private BoxCollider2D box;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        highlight.SetActive(true);
        box = GetComponent<BoxCollider2D>();

        if (PlayerPrefs.GetInt("nbField") > 0)
        {
            nbField = PlayerPrefs.GetInt("nbField");
        }
        else
        {
            nbField = 0;
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            MouseButtonDown();
        }

        float camWidth = cam.orthographicSize * cam.aspect;
        float camHeight = cam.orthographicSize;

        if (this.transform.position.x > cam.transform.position.x - camWidth || this.transform.position.x < cam.transform.position.x + camWidth
            || this.transform.position.y > cam.transform.position.x - camHeight || this.transform.position.y < cam.transform.position.y + camHeight)
        {
            this.spriteRenderer.enabled = true;
            if (script.isBuilding)
            {
                highlight.SetActive(true);
            }
            else
            {
                highlight.SetActive(false);
            }
        }
        else
        {
            this.spriteRenderer.enabled = false;
        }


    }

    public void SetBuildings(int _buildingIndex)
    {
        int width = 0;
        int height = 0;

        BuildTile[] buildTiles = new BuildTile[0];
        int x = 0;

        GameObject tempObject = null;

        BoxCollider2D boxCollider = null;


        switch ((building)_buildingIndex)
        {
            case building.ALAMBIC:
                width = 2;
                height = 2;


                tempObject = new GameObject();
                tempObject.transform.position = new Vector3(transform.position.x, transform.position.y, 0);
                tempObject.name = "Alambic";
                tempObject.transform.parent = gridContainer.transform;
                SpriteRenderer spriteRenderer = tempObject.AddComponent<SpriteRenderer>();
                spriteRenderer.sortingOrder = 150;
                spriteRenderer.sortingLayerName = "Building";
                tempObject.AddComponent<Animator>();
                Animator animator = tempObject.GetComponent<Animator>();
                animator.runtimeAnimatorController = bubbleAnimation;


                boxCollider = tempObject.AddComponent<BoxCollider2D>();
                boxCollider.transform.position = new Vector3(transform.position.x + 0.65f, transform.position.y + 0.65f, 0);
                boxCollider.size = new Vector2(width * 1.28f, height * 1.28f);

                AlambicUpgrade tempUp = tempObject.AddComponent<AlambicUpgrade>();
                tempObject.AddComponent<UIHook>();
                tempObject.AddComponent<UIHook>();
                tempUp.upgrade = upgradeButton;
                tempUp.Inventory = AlambicUpgradeButton;
                tempUp.alambicLight = alambicLight;
                tempUp.alambicLight2 = alambicLight1;
                tempUp.alambicLight3 = alambicLight2;
                tempUp.alambicSpritesUpgrade1 = alambicSpritesUpgrade1;
                tempUp.alambicSpritesUpgrade2 = alambicSpritesUpgrade2;
                tempUp.list = list;
                tempUp.posInGrid = new Vector2(pos.x + width, pos.y + height);
                int indexX = (int)(pos.x + width);
                int indexY = (int)(pos.y + height);
                tempUp.buildId = PlayerPrefs.GetInt("Building Manager " + (pos.x + width) + (pos.y + height) + " id");
                tempUp.level = PlayerPrefs.GetInt("Building Manager " + (pos.x + width) + (pos.y + height) + " level");
                spriteRenderer.sortingLayerName = "Bubble";







                for (int j = 0; j < height; j++)
                {
                    for (int i = 0; i < width; i++)
                    {
                        x++;

                        Array.Resize(ref buildTiles, x);
                        buildTiles[x - 1] = gridRef.gridObjects[i + (int)pos.x, (int)pos.y - j];


                    }
                }

                BuildingCreation.Alambic(buildTiles, spriteContainer.spritesAlambic, tempObject, true);

                if (tempUp.level != 1)
                {
                    tempUp.ReloadUpgrade();
                }
                break;
            case building.HOUSE:
                width = 3;
                height = 2;

                tempObject = new GameObject();
                tempObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, 0);
                tempObject.name = "House";
                tempObject.transform.parent = gridContainer.transform;

                boxCollider = tempObject.AddComponent<BoxCollider2D>();
                boxCollider.transform.position = new Vector3(transform.position.x + 1.25f, transform.position.y + 0.65f, 0);


                boxCollider.size = new Vector2(width * 1.28f, height * 1.28f);


                HouseUpgrade tempUp1 = tempObject.AddComponent<HouseUpgrade>();
                tempObject.AddComponent<UIHook>();
                tempUp1.upgrade = upgradeButton;
                tempUp1.houseLight = HouseLight;
                tempUp1.houseLight2 = HouseLight1;
                tempUp1.HouseLight3 = HouseLight2;
                tempUp1.houseSpritesUpgrade1 = HouseSpritesUpgrade1;
                tempUp1.houseSpritesUpgrade2 = HouseSpritesUpgrade2;
                tempUp1.posInGrid = new Vector2(pos.x + width, pos.y + height);
                tempUp1.buildId = PlayerPrefs.GetInt("Building Manager " + (pos.x + width) + (pos.y + height) + " id");
                tempUp1.level = PlayerPrefs.GetInt("Building Manager " + (pos.x + width) + (pos.y + height) + " level");


                for (int j = 0; j < height; j++)
                {
                    for (int i = 0; i < width; i++)
                    {
                        x++;


                        Array.Resize(ref buildTiles, x);
                        buildTiles[x - 1] = gridRef.gridObjects[i + (int)pos.x, (int)pos.y - j];


                    }
                }

                BuildingCreation.House(buildTiles, spriteContainer.spritesHouse, tempObject, true);

                if (tempUp1.level != 1)
                {
                    tempUp1.ReloadUpgrade();
                }
                break;
            case building.SILO:
                width = 2;
                height = 2;

                tempObject = new GameObject();
                tempObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, 0);
                tempObject.name = "Silo";
                tempObject.transform.parent = gridContainer.transform;

                boxCollider = tempObject.AddComponent<BoxCollider2D>();
                boxCollider.transform.position = new Vector3(transform.position.x + 0.65f, transform.position.y + 0.65f, 0);
                boxCollider.size = new Vector2(width * 1.28f, height * 1.28f);


                SiloScript tempUp2 = tempObject.AddComponent<SiloScript>();
                tempObject.AddComponent<UIHook>();
                tempUp2.upgrade = upgradeButton;
                tempUp2.siloLight = siloLight;
                tempUp2.siloLight2 = siloLight1;
                tempUp2.siloLight3 = siloLight2;
                tempUp2.siloSpritesUpgrade1 = siloSpritesUpgrade1;
                tempUp2.siloSpritesUpgrade2 = siloSpritesUpgrade2;
                tempUp2.posInGrid = new Vector2(pos.x + width, pos.y + height);
                tempUp2.buildId = PlayerPrefs.GetInt("Building Manager " + (pos.x + width) + (pos.y + height) + " id");
                tempUp2.level = PlayerPrefs.GetInt("Building Manager " + (pos.x + width) + (pos.y + height) + " level");


                for (int j = 0; j < height; j++)
                {
                    for (int i = 0; i < width; i++)
                    {
                        x++;


                        Array.Resize(ref buildTiles, x);
                        buildTiles[x - 1] = gridRef.gridObjects[i + (int)pos.x, (int)pos.y - j];
                    }
                }

                BuildingCreation.Silo(buildTiles, spriteContainer.spritesSilo, tempObject, true);
                if (tempUp2.level != 1)
                {
                    tempUp2.ReloadUpgrade();
                }
                break;
            case building.STORAGE:
                width = 2;
                height = 3;

                tempObject = new GameObject();
                tempObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, 0);
                tempObject.name = "Storage";
                tempObject.transform.parent = gridContainer.transform;

                boxCollider = tempObject.AddComponent<BoxCollider2D>();
                boxCollider.transform.position = new Vector3(transform.position.x + 0.65f, transform.position.y + 1.25f, 0);
                boxCollider.size = new Vector2(width * 1.28f, height * 1.28f);

                StorageUpgrade tempUp3 = tempObject.AddComponent<StorageUpgrade>();
                tempObject.AddComponent<UIHook>();
                tempUp3.upgrade = upgradeButton;
                tempUp3.StorageLight = StorageLight;
                tempUp3.StorageLight2 = StorageLight1;
                tempUp3.StorageLight3 = StorageLight2;
                tempUp3.StorageSpritesUpgrade1 = StorageSpritesUpgrade1;
                tempUp3.StorageSpritesUpgrade2 = StorageSpritesUpgrade2;
                tempUp3.posInGrid = new Vector2(pos.x + width, pos.y + height);

                tempUp3.buildId = PlayerPrefs.GetInt("Building Manager " + (pos.x + width) + (pos.y + height) + " id");
                tempUp3.level = PlayerPrefs.GetInt("Building Manager " + (pos.x + width) + (pos.y + height) + " level");


                for (int j = 0; j < height; j++)
                {
                    for (int i = 0; i < width; i++)
                    {
                        x++;


                        Array.Resize(ref buildTiles, x);
                        buildTiles[x - 1] = gridRef.gridObjects[i + (int)pos.x, (int)pos.y - j];


                    }
                }

                BuildingCreation.Storage(buildTiles, spriteContainer.spritesStorage, tempObject, true);
                if (tempUp3.level != 1)
                {
                    tempUp3.ReloadUpgrade();
                }
                break;
            case building.FIELD:
                var newField = Instantiate(fieldPrefab, this.transform.position, Quaternion.identity);
                this.tag = "Builded";
                newField.GetComponent<Farmland>().id = nbField;
                newField.GetComponent<Farmland>().gridPos = pos;

                newField.GetComponent<Farmland>().id = PlayerPrefs.GetInt("Building Manager " + (pos.x + width) + (pos.y + height) + " id", nbField);

                newField.GetComponent<Farmland>().sortingNumber = (this.GetComponent<SpriteRenderer>().sortingOrder + 10000);


                nbField++;
                newField.transform.parent = this.transform;
                break;
            default:
                break;
        }
    }

    private void MouseButtonDown()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (script.isBuilding && !EventSystem.current.IsPointerOverGameObject() && box.OverlapPoint(mousePos))
        {
            int width = 0;
            int height = 0;

            BuildTile[] buildTiles = new BuildTile[0];
            int x = 0;

            GameObject tempObject = null;

            BoxCollider2D boxCollider = null;


            switch (script.wantedBuilding)
            {
                case building.ALAMBIC:
                    if (PlayerManager.instance.DragonScale >= 250)
                    {
                        width = 2;
                        height = 2;


                        tempObject = new GameObject();
                        tempObject.transform.position = new Vector3(transform.position.x, transform.position.y, 0);
                        tempObject.name = "Alambic";
                        tempObject.transform.parent = gridContainer.transform;
                        SpriteRenderer spriteRenderer = tempObject.AddComponent<SpriteRenderer>();
                        spriteRenderer.sortingOrder = 150;
                        spriteRenderer.sortingLayerName = "Building";
                        tempObject.AddComponent<Animator>();
                        Animator animator = tempObject.GetComponent<Animator>();
                        animator.runtimeAnimatorController = bubbleAnimation;
                        spriteRenderer.sortingLayerName = "Bubble";


                        boxCollider = tempObject.AddComponent<BoxCollider2D>();
                        boxCollider.transform.position = new Vector3(transform.position.x + 0.65f, transform.position.y + 0.65f, 0);
                        boxCollider.size = new Vector2(width * 1.28f, height * 1.28f);

                        AlambicUpgrade tempUp = tempObject.AddComponent<AlambicUpgrade>();
                        tempObject.AddComponent<UIHook>();
                        tempObject.AddComponent<UIHook>();
                        tempUp.upgrade = upgradeButton;
                        tempUp.Inventory = AlambicUpgradeButton;
                        tempUp.alambicLight = alambicLight;
                        tempUp.alambicLight2 = alambicLight1;
                        tempUp.alambicLight3 = alambicLight2;
                        tempUp.alambicSpritesUpgrade1 = alambicSpritesUpgrade1;
                        tempUp.alambicSpritesUpgrade2 = alambicSpritesUpgrade2;
                        tempUp.list = list;
                        tempUp.posInGrid = new Vector2(pos.x + width, pos.y + height);

                        for (int j = 0; j < height; j++)
                        {
                            for (int i = 0; i < width; i++)
                            {
                                x++;

                                Array.Resize(ref buildTiles, x);
                                buildTiles[x - 1] = gridRef.gridObjects[i + (int)pos.x, (int)pos.y - j];


                            }
                        }

                        BuildingCreation.Alambic(buildTiles, spriteContainer.spritesAlambic, tempObject, false);
                    }






                    break;
                case building.HOUSE:
                    if (PlayerManager.instance.DragonScale >= 10)
                    {

                        width = 3;
                        height = 2;

                        tempObject = new GameObject();
                        tempObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, 0);
                        tempObject.name = "House";
                        tempObject.transform.parent = gridContainer.transform;

                        boxCollider = tempObject.AddComponent<BoxCollider2D>();
                        boxCollider.transform.position = new Vector3(transform.position.x + 1.25f, transform.position.y + 0.65f, 0);


                        boxCollider.size = new Vector2(width * 1.28f, height * 1.28f);


                        HouseUpgrade tempUp1 = tempObject.AddComponent<HouseUpgrade>();
                        tempObject.AddComponent<UIHook>();
                        tempUp1.upgrade = upgradeButton;
                        tempUp1.houseLight = HouseLight;
                        tempUp1.houseLight2 = HouseLight1;
                        tempUp1.HouseLight3 = HouseLight2;
                        tempUp1.houseSpritesUpgrade1 = HouseSpritesUpgrade1;
                        tempUp1.houseSpritesUpgrade2 = HouseSpritesUpgrade2;
                        tempUp1.posInGrid = new Vector2(pos.x + width, pos.y + height);

                        for (int j = 0; j < height; j++)
                        {
                            for (int i = 0; i < width; i++)
                            {
                                x++;


                                Array.Resize(ref buildTiles, x);
                                buildTiles[x - 1] = gridRef.gridObjects[i + (int)pos.x, (int)pos.y - j];


                            }
                        }
                        BuildingCreation.House(buildTiles, spriteContainer.spritesHouse, tempObject, false);
                    }


                    break;
                case building.SILO:
                    if (PlayerManager.instance.DragonScale >= 100)
                    {

                        width = 2;
                        height = 2;

                        tempObject = new GameObject();
                        tempObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, 0);
                        tempObject.name = "Silo";
                        tempObject.transform.parent = gridContainer.transform;

                        boxCollider = tempObject.AddComponent<BoxCollider2D>();
                        boxCollider.transform.position = new Vector3(transform.position.x + 0.65f, transform.position.y + 0.65f, 0);
                        boxCollider.size = new Vector2(width * 1.28f, height * 1.28f);


                        SiloScript tempUp2 = tempObject.AddComponent<SiloScript>();
                        tempObject.AddComponent<UIHook>();
                        tempUp2.upgrade = upgradeButton;
                        tempUp2.siloLight = siloLight;
                        tempUp2.siloLight2 = siloLight1;
                        tempUp2.siloLight3 = siloLight2;
                        tempUp2.siloSpritesUpgrade1 = siloSpritesUpgrade1;
                        tempUp2.siloSpritesUpgrade2 = siloSpritesUpgrade2;
                        tempUp2.posInGrid = new Vector2(pos.x + width, pos.y + height);

                        for (int j = 0; j < height; j++)
                        {
                            for (int i = 0; i < width; i++)
                            {
                                x++;


                                Array.Resize(ref buildTiles, x);
                                buildTiles[x - 1] = gridRef.gridObjects[i + (int)pos.x, (int)pos.y - j];
                            }
                        }

                        BuildingCreation.Silo(buildTiles, spriteContainer.spritesSilo, tempObject, false);
                    }

                    break;
                case building.STORAGE:
                    if (PlayerManager.instance.DragonScale >= 700)
                    {
                        width = 2;
                        height = 3;

                        tempObject = new GameObject();
                        tempObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, 0);
                        tempObject.name = "Storage";
                        tempObject.transform.parent = gridContainer.transform;

                        boxCollider = tempObject.AddComponent<BoxCollider2D>();
                        boxCollider.transform.position = new Vector3(transform.position.x + 0.65f, transform.position.y + 1.25f, 0);
                        boxCollider.size = new Vector2(width * 1.28f, height * 1.28f);

                        StorageUpgrade tempUp3 = tempObject.AddComponent<StorageUpgrade>();
                        tempObject.AddComponent<UIHook>();
                        tempUp3.upgrade = upgradeButton;
                        tempUp3.StorageLight = StorageLight;
                        tempUp3.StorageLight2 = StorageLight1;
                        tempUp3.StorageLight3 = StorageLight2;
                        tempUp3.StorageSpritesUpgrade1 = StorageSpritesUpgrade1;
                        tempUp3.StorageSpritesUpgrade2 = StorageSpritesUpgrade2;
                        tempUp3.posInGrid = new Vector2(pos.x + width, pos.y + height);

                        for (int j = 0; j < height; j++)
                        {
                            for (int i = 0; i < width; i++)
                            {
                                x++;


                                Array.Resize(ref buildTiles, x);
                                buildTiles[x - 1] = gridRef.gridObjects[i + (int)pos.x, (int)pos.y - j];


                            }
                        }

                        BuildingCreation.Storage(buildTiles, spriteContainer.spritesStorage, tempObject, false);
                    }

                    break;
                case building.FIELD:
                    if (PlayerManager.instance.DragonScale >= 100 && tag != "Builded")
                    {
                        AudioManager.instance.PlaySound("Landscape_Plow");
                        PlayerManager.instance.DragonScale -= 100;
                        var newField = Instantiate(fieldPrefab, this.transform.position, Quaternion.identity);
                        this.tag = "Builded";
                        newField.GetComponent<Farmland>().id = nbField;
                        newField.GetComponent<Farmland>().gridPos = pos;

                        PlayerPrefs.SetInt("Building Manager " + (pos.x + width) + (pos.y + height) + " id", nbField);
                        PlayerPrefs.SetInt("Building Manager " + (pos.x + width) + (pos.y + height) + " buil", (int)buildingIndex.FIELD);
                        PlayerPrefs.Save();

                        nbField++;

                        newField.GetComponent<Farmland>().sortingNumber = (this.GetComponent<SpriteRenderer>().sortingOrder + 10000);

                        newField.transform.parent = this.transform;
                    }

                    break;
                default:
                    break;
            }

            if (BuildingList.SearchByType(script.wantedBuilding).placeOnce)
            {
                script.DisableBuildingMod();
            }
        }

    }

    private void OnApplicationFocus(bool focus)
    {
        PlayerPrefs.SetInt("nbField", nbField);
        PlayerPrefs.Save();
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.SetInt("nbField", nbField);
        PlayerPrefs.Save();
    }

    private void OnMouseExit()
    {
        isCollide = false;
    }
}


