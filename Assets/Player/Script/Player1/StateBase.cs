using UnityEngine;
using UnityEngine.AI;

//实现简单的状态模式，每一个状态都继承自状态基类，通过开关状态来模拟状态的切换
public class StateBase : MonoBehaviour
{
    //动画控制器
    protected Animator animator;
    //导航代理
    protected NavMeshAgent agent;

    //攻击距离
    protected float attackRange = 2.0f;

  //初始化
   void Awake()
   {
        //获取组件
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
   }

   //状态切换
   public void ChangeState<T>() where T : StateBase
   {
        //获取状态
        StateBase state = GetComponent<T>();
        //关闭当前状态
        this.enabled = false;
        //切换状态
        state.enabled = true;
   }
}
