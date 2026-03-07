using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireWoodC : BuildBaseC
{
    //维护所有火药建筑
    public static List<FireWoodC> allFireWood = new List<FireWoodC>();
    void Awake()
    {
        goodsType = GoodsType.firewood;
        allFireWood.Add(this);
    }
    ~FireWoodC()
    {
        allFireWood.Remove(this);
    }
}
