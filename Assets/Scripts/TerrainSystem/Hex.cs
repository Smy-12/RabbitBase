using System.Collections.Generic;
using UnityEngine;

public class Hex : MonoBehaviour
{
    public HexType hexType;     // 地块类型
    public bool hasBuilding;    // 是否已经建造
    public List<Hex> neighbors = new List<Hex>(); // 六边形邻居

    private Renderer rend;
    private Color originalColor;

    void Start()
    {
        rend = GetComponent<Renderer>();
        originalColor = rend.material.color;
    }

    // 判断是否可以建造
    public bool CanBuild()
    {
        if (hasBuilding) return false;

        if (hexType == HexType.River || hexType == HexType.Mountain)
            return false;

        return true;
    }

    // 高亮
    public void Highlight()
    {
        rend.material.color = Color.red;
    }

    // 取消高亮
    public void ResetColor()
    {
        rend.material.color = originalColor;
    }

    // 建造完成
    public void SetBuilding()
    {
        hasBuilding = true;
    }
    public void AddNeighbor(Hex hex)
    {
        if (!neighbors.Contains(hex))
        {
            neighbors.Add(hex);
        }
    }
    public bool IsNeighbor(Hex hex)
    {
        return neighbors.Contains(hex);
    }
    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        foreach (Hex n in neighbors)
        {
            Gizmos.DrawLine(transform.position, n.transform.position);
        }
    }
}