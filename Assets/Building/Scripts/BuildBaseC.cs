using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//生产类建筑基类
public class BuildBaseC : BuildBase
{
    //生产资源类型
    protected GoodsType goodsType;
    //生产资源能力
    protected int speed = 10;

    //计时器
    protected float timer;
    //进行一次生产
    protected void Produce()
    {
        switch(goodsType)
        {
            case GoodsType.wood:
                Wood.instance.addGoods(speed, transform.position);
                break;
            case GoodsType.stone:
                Stone.instance.addGoods(speed, transform.position);
                break;
            case GoodsType.firewood:
                FireWood.instance.addGoods(speed, transform.position);
                break;
            case GoodsType.food:
                Food.instance.addGoods(speed, transform.position);
                break;
            case GoodsType.labor:
                Labor.instance.addGoods(speed, transform.position); 
                break;
        }
    }

    void Update()
    {
        //每五秒加10
        timer += Time.deltaTime;
        if(timer >= 5.0f)
        {
            timer = 0.0f;
            Produce();
        }
    }
}
