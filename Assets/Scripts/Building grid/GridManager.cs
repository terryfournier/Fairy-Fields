using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GridManager : MonoBehaviour
{

    [SerializeField] private int width, height;
    [SerializeField] private int startX, startY;

    [SerializeField] private Tile[] tileCase;

    [SerializeField] public Camera cam;

    void GenerateGrid()
    {
        GameObject parent = new GameObject("Grid");

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                
                var spawnedTile = Instantiate(tileCase[Random.Range(0, 5)], new Vector3(startX + (float)(i * 1.28), startY - (float)(j * 1.28)), Quaternion.identity);
                spawnedTile.name = $"{this.name} {i}{j}";
                spawnedTile.cam = cam;
                spawnedTile.transform.SetParent(parent.transform, false);
            }
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateGrid();
    }

    public int GetWidth()
    {
        return width;
    }
}
