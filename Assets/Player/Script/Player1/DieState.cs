using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DieState : StateBase
{
    //死亡计时器
    private float dieTimer = 0;
    void OnEnable()
    {
        //重置计时器
        dieTimer = 0;
        //播放死亡动画
        animator.SetBool("Die", true);
    }
    void Update()
    {
        //增加计时器
        dieTimer += Time.deltaTime;
        //如果计时器大于5s，玩家复活
        if(dieTimer > 2.0f)
        {
            //停止死亡动画
            animator.SetBool("Die", false);
            //重置玩家血量
            GetComponent<PlayerController>().hp = GetComponent<PlayerController>().maxHp;
            //切换到待机状态
            ChangeState<IdleState>();
        }
    }
}
