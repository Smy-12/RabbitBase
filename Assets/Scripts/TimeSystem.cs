using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//时间阶段枚举类
public enum TimePhase
{
    Day,
    Night
}
public class TimeSystem : MonoBehaviour
{
    //单例
    public static TimeSystem instance;
    //计时器
    public float timer;
    //一个周期时长
    public float period = 300f;
    //存活天数
    public int liveDays = 0;
    //是否计时
    public bool isCounting = false;
    //时间阶段
    public TimePhase timePhase = TimePhase.Day;
    //光线
    public Light sunLight;
    void Awake()
    {
        instance = this;
        isCounting = true;
    }
    void Update()
    {
        if (isCounting)
        {
            timer += Time.deltaTime;
            //根据时间设置光线亮度
            sunLight.intensity = Mathf.Sin(timer / period * Mathf.PI)  + 1;

            if (timer >= period)
            {
                timer = 0;
                liveDays++;
                isCounting = false;
            }
        }
    }

}
