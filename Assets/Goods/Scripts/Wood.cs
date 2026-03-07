using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wood : GoodsBase
{
    //单例
    public static Wood instance;
    void Awake()
    {
        instance = this;
        type = GoodsType.wood;
    }
}
