using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WoodC : BuildBaseC
{
    //维护所有伐木建筑
    public static List<WoodC> allWood = new List<WoodC>();
    void Awake()
    {
        goodsType = GoodsType.wood;
        allWood.Add(this);
    }
    ~WoodC()
    {
        allWood.Remove(this);
    }
}
