using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireWood : GoodsBase
{
    //单例
    public static FireWood instance;
    void Awake()
    {
        instance = this;
        type = GoodsType.firewood;
    }
}
