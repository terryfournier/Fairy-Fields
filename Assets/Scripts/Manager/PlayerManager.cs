using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using NaughtyAttributes;

enum buildingIndex
{
    ALAMBIC = 0,
    HOUSE = 1,
    SILO = 2,
    STORAGE = 3,
    FIELD = 4,
    NB_BUILDING_TYPE = 5,
};

public class PlayerManager : MonoBehaviour
{
    public int DragonScale;
    public int MagicPowder;
    public string PlayerName;
    public int PlayerLevel;
    public int PlayerID;
    public bool IsSoundMute;

    [SerializeField] public ItemList allTheItemInGame;
    [SerializeField] public ItemList seedList;

    // This value will have to be change when we got the actual Silo to count how much place we have in the Silo
    public int StockagePlace = 1000;

    [NonSerialized] public ExperienceHandler experienceHandler;

    [SerializeField] private int addSiloValue;
    [SerializeField] private int addStorageValue;

    //Array that contains how much building we got for each building 
    public int[] nbBuilding = new int[(int)buildingIndex.NB_BUILDING_TYPE];

    //That way you just have to do this 
    //   nbBuilding[(int)building.STORAGE]
    // On the exemple above you can get and also change the number of storage building the player have

    public Dictionary<Item, int> Items = new Dictionary<Item, int>();

    //In the end the objectif is to compare the StockagePlace value to the addition of all the value in the array to see if we can get one more

    public static PlayerManager instance;

    private int startDragonScale;
    private int startMagicPowder;
    private int startStoragePlace;

    public bool IsRestartData = false;

    public bool Local { get; set; } = false;

    [Button("Clear Inventory")] void ClearInv() => ClearInventory();
    [Button("Add Money [100 ; 500[")] void AddRandomMoney() => AddDragonScale(UnityEngine.Random.Range(100, 500));

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            LoadData();
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    //Load the data in the file with 0 has a default value
    private void LoadData()
    {
        startDragonScale = DragonScale;
        startMagicPowder = MagicPowder;
        startStoragePlace = StockagePlace;

        DragonScale = PlayerPrefs.GetInt("DragonScale", DragonScale);
        MagicPowder = PlayerPrefs.GetInt("MagicPowder", MagicPowder);
        PlayerName = PlayerPrefs.GetString("PlayerName", "users");
        PlayerLevel = PlayerPrefs.GetInt("PlayerLevel", 1);
        PlayerID = PlayerPrefs.GetInt("PlayerID", 0);
        //it's a boolean but :
        //if it's muted it's 1 if not is 0
        IsSoundMute = PlayerPrefs.GetInt("IsSoundMute", 0) == 1;

        for (int tempBuilding = 0; tempBuilding < nbBuilding.Length; ++tempBuilding)
        {
            string keyValue = "nbBuilding" + tempBuilding;
            nbBuilding[tempBuilding] = PlayerPrefs.GetInt(keyValue, 0);
        }

        foreach (Item item in allTheItemInGame.itemList)
        {
            Items.Add(item, PlayerPrefs.GetInt(item.itemName, 0));
        }

        experienceHandler = FindFirstObjectByType<ExperienceHandler>();

        if (!Local) GetComponent<FetchPlayerData>().FetchData(this); //FETCHES DATA FROM DISTANT SERVER DATABASE
    }

    private void Update()
    {
        UpdatenbBuilding();
    }

    //Save system that save the 2 data after you lose focus on the app
    private void OnApplicationFocus(bool focus)
    {
        Save();
    }

    //Does not work on phone because you never really quit a mobile application
    private void OnApplicationQuit()
    {
        Save();
    }

    public void Save()
    {
        //if (IsRestartData)
        //{
        //    return;
        //}

        PlayerPrefs.SetInt("DragonScale", DragonScale);
        PlayerPrefs.SetInt("MagicPowder", MagicPowder);
        PlayerPrefs.SetString("PlayerName", PlayerName);
        PlayerPrefs.SetInt("PlayerLevel", PlayerLevel);
        PlayerPrefs.SetInt("PlayerID", PlayerID);
        PlayerPrefs.SetInt("IsSoundMute", IsSoundMute ? 1 : 0);

        for (int tempBuilding = 0; tempBuilding < nbBuilding.Length; ++tempBuilding)
        {
            string keyValue = "nbBuilding" + tempBuilding;
            PlayerPrefs.SetInt(keyValue, nbBuilding[tempBuilding]);
        }

        foreach (Item item in Items.Keys)
        {
            PlayerPrefs.SetInt(item.itemName, Items[item]);
        }

        if (!Local) GetComponent<FetchPlayerData>().SaveData(this); //SAVES DATA TO DISTANT SERVER DATABASE

        PlayerPrefs.Save();
    }

    private void UpdatenbBuilding()
    {
        int storagePlace = startStoragePlace;
        storagePlace += nbBuilding[(int)buildingIndex.SILO] * addSiloValue;
        storagePlace += nbBuilding[(int)buildingIndex.STORAGE] * addStorageValue;
        StockagePlace = storagePlace;
    }

    public int GetItemAmount(Item item)
    {
        if (Items.ContainsKey(item))
        {
            return Items[item];
        }
        else
        {
            return 0;
        }
    }

    public void AddDragonScale(int amount)
    {
        DragonScale += amount;
    }
    public void Addplppp(int amount)
    {
        MagicPowder += amount;
    }


    public void RemoveDragonScale(int amount)
    {
        if (DragonScale >= amount)
            DragonScale -= amount;
    }

    public bool IsEnoughtPlace(int addAmount = 0)
    {
        int allTheItems = 0;
        foreach (Item currentItem in allTheItemInGame.itemList)
        {
            allTheItems += Items[currentItem];
        }

        return StockagePlace > allTheItems + addAmount - 1;
    }

    public void AddItems(Item item, int amount)
    {
        if (Items.ContainsKey(item) && IsEnoughtPlace(amount))
        {
            Items[item] += amount;
        }
    }

    public void RemoveItem(Item item, int amount)
    {
        if (Items.ContainsKey(item))
        {
            Items[item] -= amount;
        }
    }

    public bool CanBuy(int amount, bool isDragonScale = true)
    {
        return isDragonScale ? (DragonScale >= amount) : (MagicPowder >= amount);
    }

    public bool HavePlppp(int amount)
    {
        return MagicPowder >= amount;
    }

    public void RemovePlppp(int amount)
    {
        if (MagicPowder >= amount)
        {
            MagicPowder -= amount;
        }
    }

    //=== TMP ==//
    void GenerateInventory()
    {
        foreach (Item item in allTheItemInGame.itemList)
        {
            if (UnityEngine.Random.Range(0, 4) == 0)
            {
                AddItems(item, UnityEngine.Random.Range(0, 256));
            }
        }
    }

    public void ResetPlayerManagerData()
    {
        //ClearInventory();
        //PlayerID = 0;

        //for (int tempBuilding = 0; tempBuilding < nbBuilding.Length; ++tempBuilding)
        //{
        //    nbBuilding[tempBuilding] = 0;
        //}
    }

    public void ClearInventory()
    {
        for (int i = 0; i < Items.Count; i++)
        {
            Items[allTheItemInGame.itemList[i]] = 0;
        }

        PlayerPrefs.Save();
    }

    public void AddAllSeedItem()
    {
        for (int i = 0; i < seedList.itemList.Count; i++)
        {
            AddItems(seedList.itemList[i], 1);
        }
    }

    public void SetInventoryMaxSize()
    {
        StockagePlace = int.MaxValue;
    }

    public void ResetAllPlayerData()
    {
        ClearInventory();

        DragonScale = 0;
        MagicPowder = 0;
        PlayerName = "Player";
        PlayerLevel = 1;
        StockagePlace = 100;
        PlayerID = 0;
        IsSoundMute = false;

        for (int tempBuilding = 0; tempBuilding < nbBuilding.Length; ++tempBuilding)
        {
            nbBuilding[tempBuilding] = 0;
        }
    }
}
