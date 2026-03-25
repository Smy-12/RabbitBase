using UnityEngine;
using BuildSystem;
namespace BuildSystem
{
    public enum BuildingType
    {
        FoodC,
        LaborC,
        FireWoodC,
        CannonA,
        Wall,
        StoneC,
        WoodC
    }
}


public class BuildType : MonoBehaviour
{
    BuildManager buildManager;

    public void setFoodC()
    {
        buildManager.curType = BuildingType.FoodC;
    }
    public void setLaborC()
    {
        buildManager.wallMode = false;
        buildManager.curType = BuildingType.LaborC;
    }
    public void setFireWoodC()
    {
        buildManager.wallMode = false;
        buildManager.curType = BuildingType.FireWoodC;
    }
    public void setCannonA()
    {
        buildManager.wallMode = false;
        buildManager.curType = BuildingType.CannonA;
    }
    public void setWall()
    {
        buildManager.wallMode = true;
        buildManager.curType = BuildingType.Wall;
    }
    public void setStoneC()
    {
        buildManager.wallMode = false;
        buildManager.curType = BuildingType.StoneC;
    }
    public void setWoodC()
    {
        buildManager.wallMode = false;
        buildManager.curType = BuildingType.WoodC;
    }
    void Awake()
    {
        buildManager = BuildManager.Instance;
    }
}
