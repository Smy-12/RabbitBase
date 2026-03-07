using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonA : BuildBaseA
{
    //维护所有加农炮
    public static List<CannonA> allCannonA = new List<CannonA>();
    //加农炮炮弹预制体
    public GameObject cannonBallPre;
    //攻击目标
    public Transform attackTarget;
    //计时器
    public float timer;
    //进行一次攻击
    public override void Attack()
    {
        if(attackTarget == null)
        {
            return;
        }
        //创建炮弹,并设置位置和目标
        
    }

    void Update()
    {
        timer += Time.deltaTime;
        //检测攻击范围内的敌人
        if(timer >= atkInterval)
        {
            //搜索攻击范围内带有Enemy标签的物体
            GameObject[] enemy = GameObject.FindGameObjectsWithTag("Enemy");
            //选择最近的敌人
            
        }
    }
}
