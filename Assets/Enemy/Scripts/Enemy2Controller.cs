using UnityEngine;
using UnityEngine.AI;

public class Enemy2Controller : EnemyBase
{
    //远程投掷物
    public GameObject arrowPre;
    void Awake()
    {
        hp = 100;
        atkRange = 10;
    }
    void Start()
    {
        //获取组件
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        //获取玩家和基地
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerControll>();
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
    public override void takeDamage(int damage)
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
        //开启导航
        agent.isStopped = false;
        //计算距离
        Vector3 disPlayer = player.transform.position - transform.position;
        Vector3 disHome = home.transform.position - transform.position;
        //设置目标为距离较近的一个
        target = disPlayer.magnitude < disHome.magnitude ? player : home;
        //如果距离小于攻击范围
        if(target != null && Vector3.Distance(transform.position, target.transform.position) < atkRange)
        {
            //切换状态为攻击
            state = EnemyState.Attack;
            return;
        }  
        //设置导航目的地为目标位置
        agent.SetDestination(target.transform.position);
        //设置动画参数
        animator.SetBool("IsRun", true);
        animator.SetBool("IsAttack", false);
    }
    //停止移动
    public void stopMove()
    {
        agent.isStopped = true;
    }

    void Attack()
    {
        //计算距离
        Vector3 disPlayer = player.transform.position - transform.position;
        Vector3 disHome = home.transform.position - transform.position;
        target = disPlayer.magnitude < disHome.magnitude ? player : home; 
        if(target != null && Vector3.Distance(transform.position, target.transform.position) < atkRange)
        {                           
            //设置动画参数
            animator.SetBool("IsRun", false);
            animator.SetBool("IsAttack", true);
        }
        else
        {
            //切换状态为移动
            state = EnemyState.Move;
            agent.isStopped = false;
        }
    }
    //朝向攻击目标
    public void lookAtTarget()
    {
        transform.LookAt(target.transform.position);
    }
    public void attackFunc()
    {
            
        //实例化箭头
        GameObject arrow = Instantiate(arrowPre, transform.position + Vector3.up, Quaternion.identity);
        //设置箭头目标
        arrow.GetComponent<Arrow>().target = target.transform;
        //设置箭头伤害
        arrow.GetComponent<Arrow>().damage = atk;
        //设置箭头速度
        arrow.GetComponent<Arrow>().speed = 10;
        //设置箭头存在时间
        arrow.GetComponent<Arrow>().existTime = 3;
    }
    //绘制攻击范围
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, atkRange);
    }
}
