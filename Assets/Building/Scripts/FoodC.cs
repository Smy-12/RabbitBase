using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoodC : BuildBaseC
{
    //维护所有食物建筑
    public static List<FoodC> allFood = new List<FoodC>();
    void Awake()
    {
        goodsType = GoodsType.food;
        allFood.Add(this);
    }
    ~FoodC()
    {
        allFood.Remove(this);
    }
}
