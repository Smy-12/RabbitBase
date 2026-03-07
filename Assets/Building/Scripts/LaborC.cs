using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaborC : BuildBaseC
{
    //维护所有人力建筑
    public static List<LaborC> allLabor = new List<LaborC>();
    void Awake()
    {
        goodsType = GoodsType.labor;
        allLabor.Add(this);
    }

    ~LaborC()
    {
        allLabor.Remove(this);
    }
}
