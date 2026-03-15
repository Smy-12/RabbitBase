using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//攻击类建筑基类
public class BuildBaseA : BuildBase
{
    //攻击相关参数
    public int atk;
    public int atkInterval;
    public int atkRange;

    //进行一次攻击
    public virtual void Attack()
    {

    }
}
