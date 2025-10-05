using UnityEngine;

public class BuildingCreation : MonoBehaviour
{

    /// <summary>
    /// Create a alambic at the choosen position
    /// </summary>
    /// <param name="tiles" the tiles in left to right and up to down to crate the building></param>
    /// <param name="sprites the sprites in left to right and up to down to crate the building"></param>
    public static void Alambic(BuildTile[] tiles, Sprite[] sprites, GameObject container, bool isLoading)
    {
        int i = 0;
        bool isSet = false;
        foreach (var item in tiles)
        {
            if (item.tag == "Builded")
            {
                isSet = true;
            }
        }

        if (!isSet)
        {
            foreach (var item in tiles)
            {
                tiles[i].transform.parent = container.transform;
                if (i % 2 == 1)
                {
                    item.spriteRenderer.size = new Vector2(192, 192);
                }
                item.tag = "Builded";
                item.spriteRenderer.sprite = sprites[i];
                i++;
            }
            PlayerPrefs.SetInt(tiles[0].name + " buil", (int)buildingIndex.ALAMBIC);

            if (!isLoading)
            {
                PlayerManager.instance.DragonScale -= 250;
            }
        }
        else
        {
            Destroy(container);
        }
    }

    public static void House(BuildTile[] tiles, Sprite[] sprites, GameObject container, bool isLoading)
    {
        int i = 0;
        bool isSet = false;
        foreach (var item in tiles)
        {
            if (item.tag == "Builded")
            {
                isSet = true;
            }
        }

        if (!isSet)
        {
            foreach (var item in tiles)
            {
                tiles[i].transform.parent = container.transform;
                if (i % 2 == 1)
                {
                    item.spriteRenderer.size = new Vector2(197, 197);
                }
                item.tag = "Builded";
                item.spriteRenderer.sprite = sprites[i];

                i++;


            }
            PlayerPrefs.SetInt(tiles[0].name + " buil", (int)buildingIndex.HOUSE);

            if (!isLoading)
            {
                PlayerManager.instance.DragonScale -= 10;
            }
        }
        else
        {
            Destroy(container);
        }
    }

    public static void Silo(BuildTile[] tiles, Sprite[] sprites, GameObject container, bool isLoading)
    {
        int i = 0;
        bool isSet = false;
        foreach (var item in tiles)
        {
            if (item.tag == "Builded")
            {
                isSet = true;
            }
        }

        if (!isSet)
        {
            foreach (var item in tiles)
            {
                tiles[i].transform.parent = container.transform;
                if (i % 2 == 1)
                {
                    item.spriteRenderer.size = new Vector2(169, 169);
                }
                item.tag = "Builded";
                item.spriteRenderer.sprite = sprites[i];


                i++;


            }
            PlayerPrefs.SetInt(tiles[0].name + " buil", (int)buildingIndex.SILO);

            if (!isLoading)
            {
                PlayerManager.instance.DragonScale -= 100;
            }
        }
        else
        {
            Destroy(container);
        }
    }

    public static void Storage(BuildTile[] tiles, Sprite[] sprites, GameObject container, bool isLoading)
    {
        int i = 0;
        bool isSet = false;
        foreach (var item in tiles)
        {
            if (item.tag == "Builded")
            {
                isSet = true;
            }
        }

        if (!isSet)
        {
            foreach (var item in tiles)
            {
                tiles[i].transform.parent = container.transform;
                if (i % 2 == 1)
                {
                    item.spriteRenderer.size = new Vector2(192, 192);
                }
                item.tag = "Builded";
                item.spriteRenderer.sprite = sprites[i];



                i++;


            }
            PlayerPrefs.SetInt(tiles[0].name + " buil", (int)buildingIndex.STORAGE);

            if (!isLoading)
            {
                PlayerManager.instance.DragonScale -= 700;
            }
        }
        else
        {
            Destroy(container);
        }
    }
}
