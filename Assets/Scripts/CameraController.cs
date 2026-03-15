using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    //摄像头跟随目标
    public Transform target;
    //摄像头与目标的偏移量
    private Vector3 offset = new Vector3(0, 7, -4);
    void Start()
    {
        //如果目标为空
        if(target == null)
        {
            //设置目标为玩家
            target = GameObject.FindGameObjectWithTag("Player").transform;
        }
    }
    void LateUpdate()
    {
        //摄像头位置=目标位置+偏移量
        transform.position = target.position + offset;
    }
}
