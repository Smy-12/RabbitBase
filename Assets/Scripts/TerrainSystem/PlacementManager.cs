using System.Collections.Generic;
using UnityEngine;

public class PlacementManager : MonoBehaviour
{
    public Grid hexGrid;
    public GameObject hexPrefab;
    public LayerMask groundMask;

    // 用于防止重复生成
    public HashSet<Vector3Int> placedCells = new HashSet<Vector3Int>();
}