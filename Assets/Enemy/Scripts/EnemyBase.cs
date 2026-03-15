using UnityEngine;
using UnityEngine.AI;
//敌人状态
public enum EnemyState
{
    Move,   //移动
    Attack, //攻击
}
public class EnemyBase : AttackTarget
{
      //敌人攻击力
    public int atk = 10;
    //敌人奖励经验
    public int rewardExp = 20;
    //敌人动画组件
    public Animator animator;
    //敌人状态，默认为移动
    public EnemyState state = EnemyState.Move;
    //玩家
    public PlayerControll player;
    //基地
    public HomeController home;
    //导航代理
    public NavMeshAgent agent;
    //攻击范围
    public float atkRange;
    //当前目标
    public AttackTarget target = null;
    public override void takeDamage(int damage)
    {
        throw new System.NotImplementedException();
    }
}
