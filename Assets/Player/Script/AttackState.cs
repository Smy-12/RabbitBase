using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AttackState : StateBase
{
    [HideInInspector]
    //攻击目标
    public EnemyController target = null;
    //攻击特效
    public GameObject attackEffect;

    void OnEnable()
    {
        //随机攻击动作
        int num = Random.Range(0, 3);
        //设置为随机的动画
        animator.SetFloat("Blend", num);
        //播放攻击动画
        animator.SetTrigger("Attack");
        //面向敌人
        transform.rotation = Quaternion.LookRotation(target.transform.position - transform.position, Vector3.up);
        //0.5s后执行攻击方法
        Invoke("Hit", 0.5f);
        //0.9s后切换到待机状态
        Invoke("ChangeIdle", 0.9f);
    }
    void Hit()
    {
        //如果目标存在
        if(target != null)
        {
            //实例化攻击特效
            //Instantiate(attackEffect, target.transform);
            //调用敌人受伤方法
            target.takeDamage(GetComponent<PlayerController>().atk);
        }
    }
    void ChangeIdle()
    {
        //切换到待机状态
        ChangeState<IdleState>();
    }   

    void Update()
    {
        //如果角色血量<=0
        if(GetComponent<PlayerController>().hp <= 0)
        {
            //切换到死亡状态
            ChangeState<DieState>();
        }
    }
}
