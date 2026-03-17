using UnityEngine;
using HexTiles;

public class HexTileSelector : MonoBehaviour
{
    public Camera cam;

    // 六边形地块直径（必须和地图生成时一致）
    public float tileDiameter = 1f;

    void Start()
    {
        // 如果没有手动指定Camera，自动使用MainCamera
        if (cam == null)
        {
            cam = Camera.main;
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            SelectTile();
        }
    }

    void TryBuild(GameHexTile tile)
    {
        if (tile.terrain == TerrainType.Water)
        {
            Debug.Log("Cannot build on water");
            return;
        }

        if (tile.building != BuildingType.None)
        {
            Debug.Log("Tile already has building");
            return;
        }

        tile.building = BuildingType.City;

        Debug.Log("City built!");
    }

    void SelectTile()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Vector3 pos = hit.point;

            // 世界坐标 -> Hex坐标
            HexCoords coords = HexCoords.FromPosition(pos, tileDiameter);

            // 从地图获取tile
            GameHexTile tile = HexGameController.Instance.map.GetTile(coords);

            if (tile != null)
            {
                if (BuildManager.Instance.buildMode)
                {
                    TryBuild(tile);
                }
            }
        }
    }
}