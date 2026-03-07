using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Labor : GoodsBase
{
    //单例
    public static Labor instance;
    void Awake()
    {
        instance = this;
        type = GoodsType.labor;
    }
}
