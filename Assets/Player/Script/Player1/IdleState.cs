using System;
using UnityEngine;

public class IdleState : StateBase
{
   //进入状态
   void OnEnable()
   {
        //播放待机动画
        animator.SetBool("Move", false);
   }

   void Update()
   {
        //如果玩家血量<=0
        if(PlayerController.instance.hp <= 0)
        {
            //切换到死亡状态
            ChangeState<DieState>();
        }
      
        #region 鼠标点击移动
        //如果单机鼠标右键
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
                    //获得移动状态
                    MoveState state = GetComponent<MoveState>();
                    //设置移动状态的目标位置
                    state.targetPoint = hit.point;
                    //清空移动目标
                    state.targetTransform = null;
                    //切换到移动状态
                    ChangeState<MoveState>();
                }
                //如果点击敌人
                if(hit.collider.tag == "Enemy")
                {
                    //获取移动状态
                    MoveState state = GetComponent<MoveState>();
                    //设置移动状态的目标位置
                    state.targetTransform = hit.transform;
                    //清空移动目标
                    state.targetPoint = Vector3.zero;
                    //切换到移动状态
                    ChangeState<MoveState>();
                }
            }
        }
        #endregion  
        //如果按下Q键
        if(Input.GetKeyDown(KeyCode.Q))
        {
            //切换到技能状态
            ChangeState<SkillState>();
        }
   }
}
