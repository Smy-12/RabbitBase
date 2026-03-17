using UnityEngine;
using HexTiles;

public class HexGameController : MonoBehaviour
{

    public static HexGameController Instance;

    public GameHexMap map = new GameHexMap();

    void Awake()
    {
        Instance = this;
    }

    public void RegisterTile(HexCoords coords)
    {
        map.AddTile(coords);
    }

}