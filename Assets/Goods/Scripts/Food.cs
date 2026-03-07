using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Food : GoodsBase
{
    //单例
    public static Food instance;
    void Awake()
    {
        instance = this;
        type = GoodsType.food;
    }
}
