using UnityEngine;

public class HexNeighborInitializer : MonoBehaviour
{
    void Start()
    {
        Hex[] allHex = FindObjectsOfType<Hex>();

        float neighborDistance = 2.5f; // 根据你的hex大小调整

        for (int i = 0; i < allHex.Length; i++)
        {
            for (int j = i + 1; j < allHex.Length; j++)
            {
                float dist = Vector3.Distance(
                    allHex[i].transform.position,
                    allHex[j].transform.position
                );

                if (dist < neighborDistance)
                {
                    allHex[i].AddNeighbor(allHex[j]);
                    allHex[j].AddNeighbor(allHex[i]);
                }
            }
        }

        Debug.Log("Hex neighbors initialized");
    }

}