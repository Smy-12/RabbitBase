using UnityEngine;

public class BuildUIManger : MonoBehaviour
{
    public static BuildUIManger instance;
    //建筑面板是否显示
    private bool isBuildPanelShow = false;
    //建筑面板ui物体
    public GameObject buildPanel;
    //是否正在建造
    private bool isBuilding = false;
    //建筑脚本
    public BuildManager buildManager;
    public void changeBuildPanel()
    {
        if(isBuilding) return;
        isBuildPanelShow = !isBuildPanelShow;
        buildPanel.SetActive(isBuildPanelShow);
    }
    //进入建造模式
    public void enterBuilding()
    {
        buildPanel.SetActive(false);
        buildManager.enabled = true;
        isBuilding = true;
    }
    //建造完成
    public void buildComplete()
    {
        isBuilding = false;
        isBuildPanelShow = false;
        buildManager.enabled = false;
    }
    //返回建造
    public void returnBuild()
    {
        isBuilding = false;
        buildPanel.SetActive(true);
        buildManager.enabled = false;
    }

    void Awake()
    {
        instance = this;
        buildManager = GetComponent<BuildManager>();
    }
    void Update()
    {
        if(isBuilding)
        {
            //如果点击右键则返回建造
            if(Input.GetMouseButtonDown(1))
            {
                returnBuild();
            }
        }
    }
}
