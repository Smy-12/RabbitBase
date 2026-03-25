using UnityEngine;
using System.Collections.Generic;
using BuildSystem;
public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance;
    private Hex currentHex;
    public bool wallMode = false;   
   
    //字典存储建筑预制体
    private Dictionary<BuildingType, GameObject> buildingPrefabs;
    //当前建造的建筑类型
    public BuildingType curType;

    void Awake()
    {
        //使用具体文件夹内的prefab初始化字典
        buildingPrefabs = new Dictionary<BuildingType, GameObject>();
        buildingPrefabs.Add(BuildingType.FoodC, Resources.Load<GameObject>("Building/Prefab/FoodC"));
        buildingPrefabs.Add(BuildingType.LaborC, Resources.Load<GameObject>("Building/Prefab/LaborC"));
        buildingPrefabs.Add(BuildingType.FireWoodC, Resources.Load<GameObject>("Building/Prefab/FireWoodC"));
        buildingPrefabs.Add(BuildingType.CannonA, Resources.Load<GameObject>("Building/Prefab/Cannon/CannonA"));
        buildingPrefabs.Add(BuildingType.Wall, Resources.Load<GameObject>("Building/Prefab/Wall"));
        buildingPrefabs.Add(BuildingType.StoneC, Resources.Load<GameObject>("Building/Prefab/StoneC"));
        buildingPrefabs.Add(BuildingType.WoodC, Resources.Load<GameObject>("Building/Prefab/WoodC"));  
        // 初始化实例
        Instance = this;
    }

    //检测鼠标位置 - 显示虚化建筑
    // 当前建造的建筑prefab = buildingPrefabs[curType];
    //selectHex

    //处理建造
 
    //检测当前位置是否可建造

    //建造完成

    //不可建造
}