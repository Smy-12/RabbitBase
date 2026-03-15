using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorControll : MonoBehaviour
{
    //普通鼠标样式
    public Texture2D normalCursor;
    //敌人鼠标样式
    public Texture2D enemyCursor;
    //警告鼠标样式
    public Texture2D warningCursor;
    
    void Update()
    {
        //发射一条从游戏屏幕上的鼠标所在位置向屏幕内3D空间发射的射线
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        //射线碰撞信息
        RaycastHit hit;
        //判断该射线的碰撞结果，并将信息保存在hit中
        bool res = Physics.Raycast(ray, out hit);
        if(res)//射线有碰撞结果
        {
            //判断碰撞物体的标签
            if(hit.collider.CompareTag("Ground"))
            {
                //设置鼠标样式为普通样式
                Cursor.SetCursor(normalCursor, Vector2.zero, CursorMode.Auto);
            }
            else if(hit.collider.CompareTag("Enemy"))    
            {
                //设置鼠标样式为敌人样式
                Cursor.SetCursor(enemyCursor, Vector2.zero, CursorMode.Auto);
            }
            else 
            {
                //设置鼠标样式为警告样式
                Cursor.SetCursor(warningCursor, Vector2.zero, CursorMode.Auto);
            }
        }
    }
}
