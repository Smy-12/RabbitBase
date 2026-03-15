using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HomeController : AttackTarget
{
    public static HomeController instance;
    void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        //设置基地血量ui
        UIManager.instance.setHomeHp(hp);
    }

    //基地受伤
    public override void takeDamage(int damage)
    {
        //基地血量减少
        hp -= damage;
        //如果基地血量小于等于0
        if(hp <= 0)
        {
            //游戏结束
            Debug.Log("Game Over!");
        }
        //设置基地血量ui
        UIManager.instance.setHomeHp(hp);
    }
    public override void heal(int value)
    {
        //基地血量增加
        hp += value;
        //如果基地血量大于最大血量
        if(hp > maxHp)
        {
            //基地血量等于最大血量
            hp = maxHp;
        }
        //设置基地血量ui
        UIManager.instance.setHomeHp(hp);
    }
}
