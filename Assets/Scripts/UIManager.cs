using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    //单例
    public static UIManager instance;
    //基地血量文本
    private Text HomeHpText;
    //玩家血量条
    private Slider PlayerHpSlider;
    //漂浮文本预制件
    public GameObject FloatingTextPre;
    //漂浮UI预制件
    public GameObject FloatingUIPre;
    //字典保存漂浮文本与漂浮时间
    private Dictionary<RectTransform, float> dic;
    //列表保存漂浮文本
    private List<RectTransform> list;

    void Awake()
    {
        instance = this;
        //获取文本控件
        HomeHpText = GetComponentInChildren<Text>();
        //获取血量条控件    
        PlayerHpSlider = GetComponentInChildren<Slider>();
        //初始化字典和列表
        dic = new Dictionary<RectTransform, float>();
        list = new List<RectTransform>();
    }
    //显示一个漂浮文本，参数设置为3D坐标和文本内容
    public void showFloatingText(Vector3 pos, string content, float duration = 1.0f)
    {
        //将3D坐标转换成屏幕坐标
        Vector2 point = Camera.main.WorldToScreenPoint(pos);
        //实例化一个漂浮文本物体
        GameObject obj = Instantiate(FloatingTextPre, transform);
        //设置文本
        obj.GetComponent<Text>().text = content;
        RectTransform trans = obj.GetComponent<RectTransform>();
        trans.position = point;
        //将漂浮文本加入字典，并设置存活时间
        dic.Add(trans, duration);
        //将漂浮文本加入管理列表
        list.Add(trans);
    }
    //显示一个漂浮UI
    public void showFloatingUI(Vector3 pos, Sprite sprite, string content, float duration = 1.0f)
    {
        //将3D坐标转换成屏幕坐标
        Vector2 point = Camera.main.WorldToScreenPoint(pos);
        //实例化一个漂浮文本物体
        GameObject obj = Instantiate(FloatingUIPre, transform);
        //设置子物体精灵和文本
        obj.transform.GetChild(0).GetComponent<Image>().sprite = sprite;
        obj.GetComponentInChildren<Text>().text = content;
        
        //设置位置
        RectTransform trans = obj.GetComponent<RectTransform>();
        trans.position = point;
        //将漂浮文本加入字典，并设置存活时间
        dic.Add(trans, duration);
        //将漂浮文本加入管理列表
        list.Add(trans);
    }
    public void setHomeHp(int hp)
    {
        //设置文本
        HomeHpText.text = "基地血量: " + hp;
    }
    public void setPlayerHp(float value)
    {
        //设置血量条(value 0-1)
        PlayerHpSlider.value = value;
    }

    void Update()
    {
        //提前声明一个需要删除的漂浮文本，默认为空
        RectTransform delObj = null;
        //遍历list
        for(int i = 0; i < list.Count; i++)
        {
            //获取当前漂浮文本
            RectTransform trans = list[i];
            //更新漂浮文本剩余时间
            dic[trans] -= Time.deltaTime;
            //如果有时间小于0的
            if(dic[trans] < 0)
            {
                delObj = trans;
            }
            //获取漂浮文本的位置
            Vector3 point = trans.position;
            //让漂浮文本向上移动
            point.y += Time.deltaTime * 100;   
            //更新漂浮文本的位置
            trans.position = point;
        }
        //如果有需要删除的漂浮文本
        if(delObj)
        {
            dic.Remove(delObj);
            list.Remove(delObj);
            Destroy(delObj.gameObject);
        }
    }
}
