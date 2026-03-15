using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    //单例
    public static PlayerAttack instance;
    //攻击检测区域
    public Animator animator;
    private Collider attackCollider;

    //是否攻击中
    public bool isAttack = false;

    public void Awake()
    {
        //设置单例
        instance = this;
    
        animator = GetComponent<Animator>();
        attackCollider = GetComponent<CapsuleCollider>();
        attackCollider.enabled = false;
    }
    public void attack()
    {
        isAttack = true;
        attackCollider.enabled = true;
        animator.SetTrigger("Attack");
        Invoke("attackEnd", 0.6f);
    }
    //攻击结束
    private void attackEnd()
    {
        isAttack = false;
        attackCollider.enabled = false;
    }
    //如果检测到攻击对象
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Enemy"))
        {
            //攻击敌人
            other.GetComponent<EnemyBase>().takeDamage(PlayerControll.instance.atk);
        }
    }
    void Update()
    {
        //输入F键
        if(Input.GetKeyDown(KeyCode.F) && !isAttack)
        {
            attack();
        }
    }
}
