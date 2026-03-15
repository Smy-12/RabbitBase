using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : MonoBehaviour
{
    //攻击目标
    public Transform target;
    //伤害
    public int damage;
    //速度
    public float speed;
    //存在时间
    public float existTime;

      void Update()
    {
        //减少存在时间
        existTime -= Time.deltaTime;
        //判断存在时间
        if(existTime <= 0)
        {
            //销毁箭头
            Destroy(gameObject);
        }
        if (target != null)
        {
            //计算距离
            Vector3 dir = target.position - transform.position;
            //计算距离
            float distance = dir.magnitude;
            //计算速度
            float step = speed * Time.deltaTime;
            //移动
            transform.Translate(dir.normalized * step);
            //判断距离
            if (distance < step)
            {
                //到达目标，销毁箭头，对目标造成伤害
                target.GetComponent<AttackTarget>().takeDamage(damage);
                Destroy(gameObject);
            }
        }
    }
}
