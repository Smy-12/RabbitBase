using System.Collections.Generic;
using HexTiles;

public class GameHexMap
{

    public Dictionary<HexCoords, GameHexTile> tiles
        = new Dictionary<HexCoords, GameHexTile>();

    public void AddTile(HexCoords coords)
    {
        tiles[coords] = new GameHexTile(coords);
    }

    public GameHexTile GetTile(HexCoords coords)
    {
        if (tiles.ContainsKey(coords))
            return tiles[coords];

        return null;
    }
}