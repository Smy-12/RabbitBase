using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stone : GoodsBase
{
    //单例
    public static Stone instance;
    void Awake()
    {
        instance = this;
        type = GoodsType.stone;
    }   
}
