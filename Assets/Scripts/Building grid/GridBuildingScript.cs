//using UnityEngine;
//using UnityEngine.Tilemaps;

//public class GridBuildingSystem : MonoBehaviour
//{
//    [SerializeField]
//    public static GridBuildingSystem current;

//    public GridLayout gridLayout;
//    public Tilemap mainTilemap;
//    public Tilemap tempTilemap;

//    private static Dictionary<Tiletype, TileBase> tileBases = new Dictionary<Tiletype, TileBase> ();

//    #region Unity Methids

//    private void Awake()
//    {
//        current = this;

//    }

//    private void Start()
//    {
//        string tilePath = @"Tiles\";
//        tileBases.Add(Tiletype.Empty, null);
//        tilesBases.Add(Tiletype.White, Ressources.Load<TileBases>(tilePath + "White"));
//        tilesBases.Add(Tiletype.Green, Ressources.Load<TileBases>(tilePath + "Green"));
//        tilesBases.Add(Tiletype.Red, Ressources.Load<TileBases>(tilePath + "Red"));

//    }

//    private void Update()
//    {

//    }

//    #endregion


//    #region Tile Management



//    #endregion

//    #region Building Placement

//    #endregion


//    public enum Tiletype
//    {
//        None,
//        White,
//        Green,
//        Red
//    }

//}
