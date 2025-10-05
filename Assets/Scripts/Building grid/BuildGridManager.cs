using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class BuildGridManager : MonoBehaviour
{

    public int width, height;
    [SerializeField] private int startX, startY;

    [SerializeField] private BuildTile tileCase;
    [SerializeReference] public buildmode script;

    [SerializeField] public Camera cam;

    [SerializeField] GameObject grid;

    [SerializeField] SpriteContainer spriteContainer;
    [SerializeField] BuildingList buildingList;

    public BuildTile[,] gridObjects;

    private int tileSize;


    [SerializeField] GameObject fieldPrefab;

    public GameObject upgradeButton;

    [Header("PropsDestuctable")]
    [SerializeField] Sprite[] propsSprite;
    [SerializeField] Sprite[] propsSpriteOL;
    [SerializeField] RuntimeAnimatorController[] propsAnim;
    [SerializeField] RuntimeAnimatorController[] propsAnimOL;
    [SerializeField] GameObject uiProps;
    [SerializeField] GameObject animUiProps;
    [SerializeField] string treeInteractSound;
    [SerializeField] string treeDestructSound;
    [SerializeField] string rockInteractSound;
    [SerializeField] string rockDestructSound;
    private bool isPropsCreated = true;
    private int nbProps = 0;

    void GenerateGrid()
    {
        gridObjects = new BuildTile[width, height];
        int nbField = 0;


        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                var spawnedTile = Instantiate(tileCase, new Vector3(startX + (float)(i * 1.28), startY - (float)(j * 1.28)), Quaternion.identity);
                spawnedTile.name = $"{this.name} {i}{j}";

                spawnedTile.script = script;
                spawnedTile.cam = cam;
                spawnedTile.pos = new Vector2(i, j);
                spawnedTile.gridRef = this;
                spawnedTile.spriteContainer = spriteContainer;

                spawnedTile.spriteRenderer.sortingLayerName = "Building";
                spawnedTile.spriteRenderer.sortingOrder = 0 + (j + i * width);
                spawnedTile.gridContainer = grid;

                spawnedTile.BuildingList = buildingList;

                spawnedTile.upgradeButton = upgradeButton;

                spawnedTile.fieldPrefab = fieldPrefab;

                spawnedTile.transform.parent = grid.transform;


                if (i <= 13 && i >= 15 && j <= 13 && j >= 15)
                {
                    spawnedTile.tag = "Builded";
                }

                if (isPropsCreated)
                {
                    if (j != 0)
                    {
                        if (((i <= 4) || (i >= 16)) || ((j <= 4) || (j >= 16)))
                        {
                            SavePropsDestructable(spawnedTile);
                        }
                    }

                }
                gridObjects[i, j] = spawnedTile;

            }
        }

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (PlayerPrefs.HasKey($"{this.name} {i}{j} Tag"))
                {
                    if (PlayerPrefs.GetInt($"{this.name} {i}{j} Tag") == 1)
                    {
                        if ((PlayerPrefs.HasKey($"{this.name} {i}{j} buil")))
                        {

                            gridObjects[i, j].SetBuildings(PlayerPrefs.GetInt($"{this.name} {i}{j} buil"));
                        }
                    }
                }
            }
        }
    }

    private void Awake()
    {
        isPropsCreated = PlayerPrefs.GetInt("isPropsCreated", 1) == 1;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //PlayerPrefs.DeleteAll();
        tileSize = (int)tileCase.GetComponent<SpriteRenderer>().size.x;
        GenerateGrid();
        if (!isPropsCreated)
        {
            LoadProps();
        }
        isPropsCreated = false;
        PlayerPrefs.SetInt("isPropsCreated", isPropsCreated ? 1 : 0);
        PlayerPrefs.SetInt("nbProps", nbProps);
    }

    private void SavePropsDestructable(BuildTile spawnedTile)
    {
        int propsCreation = Random.Range(0, 100);

        if (propsCreation < 10)
        {
            nbProps++;
            PlayerPrefs.SetInt("nbProps" + nbProps, propsCreation);
            PlayerPrefs.SetFloat("nbProps" + nbProps + "x", spawnedTile.pos.x);
            PlayerPrefs.SetFloat("nbProps" + nbProps + "y", spawnedTile.pos.y);

            CreateProps(spawnedTile, propsCreation, nbProps);

        }
    }

    private void LoadProps()
    {
        nbProps = PlayerPrefs.GetInt("nbProps", 0);
        for (int currentProps = 1; currentProps < nbProps + 1; currentProps++)
        {
            int propsType = PlayerPrefs.GetInt("nbProps" + currentProps, 0);
            int posX = (int)PlayerPrefs.GetFloat("nbProps" + currentProps + "x", 0);
            int posY = (int)PlayerPrefs.GetFloat("nbProps" + currentProps + "y", 0);

            BuildTile spawnedTile = gridObjects[posX, posY];
            CreateProps(spawnedTile, propsType, currentProps);
        }
    }

    private void CreateProps(BuildTile spawnedTile, int propsCreation, int propsID)
    {
        spawnedTile.tag = "Builded";
        spawnedTile.spriteRenderer.sprite = propsSprite[propsCreation];
        PropsDestructable props;
        UIHook uiHook;
        AnimatedPropsDestructable animProps;

        switch (propsCreation)
        {
            case 0:
                spawnedTile.AddComponent<Animator>();
                animProps = spawnedTile.AddComponent<AnimatedPropsDestructable>();
                animProps.Anim = propsAnim[0];
                animProps.OLAnim = propsAnimOL[0];
                uiHook = spawnedTile.AddComponent<UIHook>();
                uiHook.uiElement = animUiProps;
                animProps.Price = 150;
                animProps.propsID = propsID;
                animProps.InteractSound = treeInteractSound;
                animProps.DestructSound = treeDestructSound;
                animProps.isDestroyed = PlayerPrefs.GetInt("IsDestroyed" + propsID, 0) == 1;
                break;
            case 1:
                spawnedTile.AddComponent<Animator>();
                animProps = spawnedTile.AddComponent<AnimatedPropsDestructable>();
                animProps.Anim = propsAnim[1];
                animProps.OLAnim = propsAnimOL[1];
                uiHook = spawnedTile.AddComponent<UIHook>();
                uiHook.uiElement = animUiProps;
                animProps.Price = 250;
                animProps.propsID = propsID;
                animProps.InteractSound = treeInteractSound;
                animProps.DestructSound = treeDestructSound;
                animProps.isDestroyed = PlayerPrefs.GetInt("IsDestroyed" + propsID, 0) == 1;
                break;
            case 2:
                props = spawnedTile.AddComponent<PropsDestructable>();
                props.Texture = propsSprite[propsCreation];
                props.OLtexture = propsSpriteOL[propsCreation];
                uiHook = spawnedTile.AddComponent<UIHook>();
                uiHook.uiElement = uiProps;
                props.Price = 5;
                props.propsID = propsID;
                props.InteractSound = rockInteractSound;
                props.DestructSound = rockDestructSound;
                props.isDestroyed = PlayerPrefs.GetInt("IsDestroyed" + propsID, 0) == 1;
                break;
            case 3:
                props = spawnedTile.AddComponent<PropsDestructable>();
                props.Texture = propsSprite[propsCreation];
                props.OLtexture = propsSpriteOL[propsCreation];
                uiHook = spawnedTile.AddComponent<UIHook>();
                uiHook.uiElement = uiProps;
                props.Price = 50;
                props.propsID = propsID;
                props.InteractSound = rockInteractSound;
                props.DestructSound = rockDestructSound;
                props.isDestroyed = PlayerPrefs.GetInt("IsDestroyed" + propsID, 0) == 1;
                break;
            case 4:
                props = spawnedTile.AddComponent<PropsDestructable>();
                props.Texture = propsSprite[propsCreation];
                props.OLtexture = propsSpriteOL[propsCreation];
                uiHook = spawnedTile.AddComponent<UIHook>();
                uiHook.uiElement = uiProps;
                props.Price = 100;
                props.propsID = propsID;
                props.InteractSound = rockInteractSound;
                props.DestructSound = rockDestructSound;
                props.isDestroyed = PlayerPrefs.GetInt("IsDestroyed" + propsID, 0) == 1;
                break;
            case 5:
                spawnedTile.AddComponent<Animator>();
                animProps = spawnedTile.AddComponent<AnimatedPropsDestructable>();
                animProps.Anim = propsAnim[2];
                animProps.OLAnim = propsAnimOL[2];
                uiHook = spawnedTile.AddComponent<UIHook>();
                uiHook.uiElement = animUiProps;
                animProps.Price = 500;
                animProps.propsID = propsID;
                animProps.InteractSound = treeInteractSound;
                animProps.DestructSound = treeDestructSound;
                animProps.isDestroyed = PlayerPrefs.GetInt("IsDestroyed" + propsID, 0) == 1;
                break;
            case 6:
                spawnedTile.AddComponent<Animator>();
                animProps = spawnedTile.AddComponent<AnimatedPropsDestructable>();
                animProps.Anim = propsAnim[3];
                animProps.OLAnim = propsAnimOL[3];
                uiHook = spawnedTile.AddComponent<UIHook>();
                uiHook.uiElement = animUiProps;
                animProps.Price = 1000;
                animProps.propsID = propsID;
                animProps.InteractSound = treeInteractSound;
                animProps.DestructSound = treeDestructSound;
                animProps.isDestroyed = PlayerPrefs.GetInt("IsDestroyed" + propsID, 0) == 1;
                break;
            case 7:
                props = spawnedTile.AddComponent<PropsDestructable>();
                props.Texture = propsSprite[propsCreation];
                props.OLtexture = propsSpriteOL[propsCreation];
                uiHook = spawnedTile.AddComponent<UIHook>();
                uiHook.uiElement = uiProps;
                props.Price = 5;
                props.propsID = propsID;
                props.InteractSound = treeInteractSound;
                props.DestructSound = treeDestructSound;
                props.isDestroyed = PlayerPrefs.GetInt("IsDestroyed" + propsID, 0) == 1;
                break;
            case 8:
                props = spawnedTile.AddComponent<PropsDestructable>();
                props.Texture = propsSprite[propsCreation];
                props.OLtexture = propsSpriteOL[propsCreation];
                uiHook = spawnedTile.AddComponent<UIHook>();
                uiHook.uiElement = uiProps;
                props.Price = 50;
                props.propsID = propsID;
                props.InteractSound = treeInteractSound;
                props.DestructSound = treeDestructSound;
                props.isDestroyed = PlayerPrefs.GetInt("IsDestroyed" + propsID, 0) == 1;
                break;
            case 9:
                props = spawnedTile.AddComponent<PropsDestructable>();
                props.Texture = propsSprite[propsCreation];
                props.OLtexture = propsSpriteOL[propsCreation];
                uiHook = spawnedTile.AddComponent<UIHook>();
                uiHook.uiElement = uiProps;
                props.Price = 100;
                props.propsID = propsID;
                props.InteractSound = treeInteractSound;
                props.DestructSound = treeDestructSound;
                props.isDestroyed = PlayerPrefs.GetInt("IsDestroyed" + propsID, 0) == 1;
                break;
            default:
                Debug.Log("Bad value for the random props");
                break;
        }
    }

    //private void OnApplicationFocus(bool focus)
    //{
    //    if (!focus)
    //    {
    //        for (int i = 0; i < width; i++)
    //        {
    //            for (int j = 0; j < height; j++)
    //            {
    //                PlayerPrefs.SetInt($"{this.name} {i}{j} Tag", gridObjects[i, j].tag == "Builded" ? 1 : 0);
    //                PlayerPrefs.Save();
    //            }
    //        }


    //    }
    //}



    private void OnApplicationQuit()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                PlayerPrefs.SetInt($"{this.name} {i}{j} Tag", gridObjects[i, j].tag == "Builded" ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

    }
    private void OnApplicationFocus(bool focus)
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                PlayerPrefs.SetInt($"{this.name} {i}{j} Tag", gridObjects[i, j].tag == "Builded" ? 1 : 0);
                PlayerPrefs.Save();
            }
        }
    }
}
