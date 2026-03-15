using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonA : BuildBaseA
{
    //当前状态
    private enum state { Idle, Attack }
    private state currentState = state.Idle;
    //维护所有加农炮
    public static List<CannonA> allCannonA = new List<CannonA>();
    //加农炮炮弹预制体
    public GameObject cannonBallPre;
    //攻击目标
    public Transform attackTarget;
    //计时器
    public float timer;
    //炮口相对位置
    public Vector3 cannonBallOffset;
    //回血时间间隔
    private float hpInterval = 1;
    //回血量
    private int hpAdd = 1;

    void Awake()
    {
        allCannonA.Add(this);
        //设置攻击参数
        atk = 10;
        atkInterval = 1;
        atkRange = 5;
        cannonBallOffset = new Vector3(0, 0, 0.5f);
    }
    //当待机状态时
    private void HandleIdle()
    {
        if(hp < maxHp && timer >= hpInterval)
        {         
            //回血
            heal(hpAdd);
        }
        Transform nearest = GetNearestEnemy();
        // 找到敌人 → 切换到攻击状态
        if (nearest != null)
        {
            attackTarget = nearest.transform;
            currentState = state.Attack;
            timer = 0;
        }
    }
    private void HandleAttack()
    {
        // 目标不存在或超出攻击范围 → 回到Idle
        if (attackTarget == null || Vector3.Distance(transform.position, attackTarget.position) > atkRange)
        {
            attackTarget = null;
            currentState = state.Idle;
            return;
        }
        // 面向目标(仅Y轴)
        transform.LookAt(new Vector3(attackTarget.position.x, transform.position.y, attackTarget.position.z));

        // 计时器
        if (timer >= atkInterval)
        {
            timer = 0;
            GenerateCannonBall();
        }
    }
    //生成一个炮弹
    private void GenerateCannonBall()
    {
        //创建炮弹,并设置位置和目标
        GameObject cannonBall = Instantiate(cannonBallPre, transform.position, Quaternion.identity);
        //设置炮弹目标
        cannonBall.GetComponent<CannonBall>().target = attackTarget;
        //设置炮弹伤害
        cannonBall.GetComponent<CannonBall>().damage = atk;
        //设置炮弹速度
        cannonBall.GetComponent<CannonBall>().speed = 10;
        //设置炮弹存在时间
        cannonBall.GetComponent<CannonBall>().existTime = 5;
    }
    // 搜索范围内最近敌人
    private Transform GetNearestEnemy()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, atkRange);
        Transform nearest = null;
        float minDistance = Mathf.Infinity;

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                float d = Vector3.Distance(transform.position, hit.transform.position);
                if (d < minDistance)
                {
                    minDistance = d;
                    nearest = hit.transform;
                }
            }
        }
        return nearest;
    }
    void Update()
    {
        //更新计时器
        timer += Time.deltaTime;
        //根据状态处理
        switch (currentState)
        {
            case state.Idle:
                HandleIdle();
                break;
            case state.Attack:
                HandleAttack();
                break;
        }
    }
    //可视化攻击范围和炮口
    private void OnDrawGizmosSelected()
    {
        //绘制攻击范围
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, atkRange);
        //绘制炮口，小球形状
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position + cannonBallOffset, 0.05f);
    }
}
