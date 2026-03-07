using UnityEngine;
using UnityEngine.AI;

//敌人状态
enum EnemyState
{
    Move,   //移动
    Attack, //攻击
}
public class EnemyController : MonoBehaviour
{
    //敌人血量
    public int hp = 100;
    //敌人攻击力
    public int atk = 10;
    //敌人奖励经验
    public int rewardExp = 20;
    //敌人动画组件
    private Animator animator;
    //敌人状态，默认为移动
    private EnemyState state = EnemyState.Move;
    //玩家
    private PlayerController player;
    //基地
    private HomeController home;
    //导航代理
    private NavMeshAgent agent;
    //攻击范围
    public float atkRange = 2f;
    void Start()
    {
        //获取组件
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        //获取玩家和基地
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        home = GameObject.FindGameObjectWithTag("Home").GetComponent<HomeController>();
    }
    //敌人死亡
    public void die()
    {
        //添加经验
        PlayerController.instance.addExp(rewardExp);
        //销毁敌人
        Destroy(gameObject);
    }
    //敌人受到攻击
    public void takeDamage(int damage)
    {
         //让伤害进行一个随机的数值波动
        int num = Random.Range(-5, 5) + damage;
        //扣除血量
        hp -= num;
        //显示一个漂浮文本
        UIManager.instance.showFloatingText(transform.position + Vector3.up * 2, "-" + num);
        //如果血量小于等于0
        if(hp <= 0)
        {
            die();
        }
    }

    void Update()
    {
        switch(state)
        {
            case EnemyState.Move:
                //调用移动方法
                Move();
                break;
            case EnemyState.Attack:
                //调用攻击方法
                Attack();
                break;
        }
    }
    void Move()
    {
        Vector3 disPlayer = player.transform.position - transform.position;
        Vector3 disHome = home.transform.position - transform.position;
        //如果玩家或者大本营在攻击范围内
        if(disPlayer.magnitude < atkRange || disHome.magnitude < atkRange)
        {
            //切换状态为攻击
            state = EnemyState.Attack;
            return;
        }
        //开启寻路功能
        agent.isStopped = false;
        //设置寻路目标
        //目前条件为优先找最近的
        if(disPlayer.magnitude < disHome.magnitude)
        {
            agent.SetDestination(player.transform.position);
        }
        else
        {
            agent.SetDestination(home.transform.position);
        }
    }
}
