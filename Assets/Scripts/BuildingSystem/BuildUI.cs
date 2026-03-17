using UnityEngine;

public class BuildUI : MonoBehaviour
{
    public GameObject panel;

    public void Show(Vector3 worldPos)
    {
        panel.SetActive(true);
    }

    public void Hide()
    {
        panel.SetActive(false);
    }

    public void BuildHouse()
    {
        BuildManager.Instance.Build(0);
    }

    public void BuildFarm()
    {
        BuildManager.Instance.Build(1);
    }

    public void BuildTower()
    {
        BuildManager.Instance.Build(2);
    }
    public void BuildWall()
    {
        BuildManager.Instance.EnterWallMode();
        Hide();
    }
}