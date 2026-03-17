using HexTiles;

public enum TerrainType
{
    Grass,
    Water,
    Mountain,
    Desert
}

public enum BuildingType
{
    None,
    Wall,
    City
}

public class GameHexTile
{
    public HexCoords coords;

    public TerrainType terrain;

    public BuildingType building;

    public bool walkable = true;

    public GameHexTile(HexCoords c)
    {
        coords = c;
        terrain = TerrainType.Grass;
        building = BuildingType.None;
    }
}