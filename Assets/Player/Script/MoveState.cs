using UnityEngine;

public class MoveState : StateBase
{
    [HideInInspector]
    //目标位置
    public Vector3 targetPoint = Vector3.zero;
    //移动目标
    public Transform targetTransform = null;
    void OnEnable()
    {
        //如果有移动目标且目标在攻击范围内，直接切换到攻击状态
        if(targetTransform != null && Vector3.Distance(targetTransform.position, transform.position) < attackRange)
        {
            //获取攻击状态
            AttackState state = GetComponent<AttackState>();
            //设置攻击目标
            state.target = targetTransform.GetComponent<EnemyController>();
            //切换到攻击状态
            ChangeState<AttackState>();
            return;
        }
        //播放移动动画
        animator.SetBool("Move", true);
        //播放移动特效
        //transform.Find("MoveEffect").gameObject.SetActive(true);
        //开始导航
        agent.isStopped = false;
    }
  //离开状态
    private void OnDisable()
    {
        //0.5s后关闭移动特效
        //Invoke("DisableMoveEffect", 0.2f);
        //停止导航
        agent.isStopped = true;
        //停止播放移动动画
        animator.SetBool("Move", false);
    }
    //关闭移动特效
    void DisableMoveEffect()
    {
        transform.Find("MoveEffect").gameObject.SetActive(false);
    }
    void Update()
    {
        //如果角色血量<=0
        if(GetComponent<PlayerController>().hp <= 0)
        {
            //切换到死亡状态
            ChangeState<DieState>();
            return;
        }
        //如果目标位置不为0，则移动至目标位置
        if(targetPoint != Vector3.zero)
        {
            //设置导航位置
            agent.SetDestination(targetPoint);
            //如果已经到达目标位置
            if(Vector3.Distance(transform.position, targetPoint) < 0.2f)
            {
                //切换到 Idle 状态
                ChangeState<IdleState>();
            }
        }
        //如果有移动目标
        else if(targetTransform != null)
        {
            //获取玩家与目标的距离
            float dis = Vector3.Distance(transform.position, targetTransform.position);
            //如果距离小于攻击范围
            if(dis < attackRange)
            {
                //获取攻击状态
                AttackState state = GetComponent<AttackState>();
                //设置攻击目标
                state.target = targetTransform.GetComponent<EnemyController>();
                //切换到攻击状态
                ChangeState<AttackState>();
            }
            //否则
            else
            {
                //设置导航位置
                agent.SetDestination(targetTransform.position);
            }
            //如果移动中再次单机鼠标右键，说明要修改移动状态
            if(Input.GetMouseButtonDown(1))
            {
                //获取从屏幕鼠标位置到游戏场景的射线
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                //射线碰撞信息
                RaycastHit hit;
                //判断该射线的碰撞结果，并将信息保存在hit中
                bool res = Physics.Raycast(ray, out hit);
                //如果射线碰撞到了地面
                if(res)
                {
                    //如果点击地面
                    if(hit.collider.tag == "Ground")
                    {
                        //设置移动状态的目标位置
                        targetPoint = hit.point;
                        //清空移动目标
                        targetTransform = null;
                    }
                    //如果点击敌人
                    if(hit.collider.tag == "Enemy")
                    {
                        //设置移动状态的目标位置
                        targetTransform = hit.transform;
                        //清空移动目标
                        targetPoint = Vector3.zero;
                    }
                }
            }
        }
        //如果按下Q键
        if(Input.GetKeyDown(KeyCode.Q))
        {
            //切换到技能状态
            ChangeState<SkillState>();
        }
    }  
    //脚步声
    void step()
    {
        //播放脚步声
        SoundManager.instance.PlaySound("step");
    } 
}
