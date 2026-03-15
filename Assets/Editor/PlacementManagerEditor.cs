using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(PlacementManager))]
public class PlacementManagerEditor : Editor
{
    private void OnSceneGUI()
    {
        PlacementManager manager = (PlacementManager)target;

        if (Application.isPlaying) return;

        Event e = Event.current;

        if ((e.type == EventType.MouseDown || e.type == EventType.MouseDrag) && e.button == 0)
        {
            Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if ((manager.groundMask.value & (1 << hit.collider.gameObject.layer)) == 0)
                    return;

                Vector3Int cell = manager.hexGrid.WorldToCell(hit.point);

                if (manager.placedCells.Contains(cell))
                    return;

                Vector3 pos = manager.hexGrid.GetCellCenterWorld(cell);

                GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(manager.hexPrefab);
                obj.transform.position = pos;

                manager.placedCells.Add(cell);

                e.Use();
            }
        }
    }
}