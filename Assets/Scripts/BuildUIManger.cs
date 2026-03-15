using System.Collections;
using System.Collections.Generic;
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
        Debug.Log("开始建筑");
        isBuilding = true;
    }
    //建造完成
    public void buildComplete()
    {
        isBuilding = false;
        isBuildPanelShow = false;
        Debug.Log("建筑完成");
    }
    //返回建造
    public void returnBuild()
    {
        isBuilding = false;
        buildPanel.SetActive(true);
        Debug.Log("返回建造");
    }

    void Awake()
    {
        instance = this;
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
            //如果点击左键则在对应位置建造
            if(Input.GetMouseButtonDown(0))
            {
                //建造
                buildComplete();
            }
        }
    }
}
