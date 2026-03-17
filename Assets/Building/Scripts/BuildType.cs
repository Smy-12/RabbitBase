using UnityEngine;
public enum eBuildType
{
    FoodC,
    LaborC,
    StoneC,
    WoodC,
    CannonA,
    FireWoodC
}
public class BuildType : MonoBehaviour
{
    //建筑类型设置
    public void setFoodC()
    {
        BuildManager.Instance.currentBuildType = eBuildType.FoodC;
    }
    public void setLaborC()
    {
        BuildManager.Instance.currentBuildType = eBuildType.LaborC;
    }
    public void setStoneC()
    {
        BuildManager.Instance.currentBuildType = eBuildType.StoneC;
    }
    public void setWoodC()
    {
        BuildManager.Instance.currentBuildType = eBuildType.WoodC;
    }   
    public void setCannonA()
    {
        BuildManager.Instance.currentBuildType = eBuildType.CannonA;
    }
    public void setFireWoodC()
    {
        BuildManager.Instance.currentBuildType = eBuildType.FireWoodC;
    }

}
