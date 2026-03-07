using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController instance;
    //升级效果预制件
    public GameObject levelUpPre;

    //人物等级
    public int level = 1;
    //人物经验
    public int exp = 0;
    //人物血量
    public int hp = 100;
    //计时器
    private float timer = 0;

    //人物血量最大值
    public int maxHp
    {
        get{return level * 20 + 100;}
    }

    //攻击力
    public int atk
    {
        get{return level * 10 + 30;}
    }
    
    //人物受到攻击
    public void takeDamage(int damage)
    {
        //让伤害进行一个随机的数值波动
        int num = Random.Range(-5, 5) + damage;
        //扣除血量
        hp -= num;
        //更新血量条
        UIManager.instance.setPlayerHp((float)hp / maxHp);
        //显示一个漂浮文本
        UIManager.instance.showFloatingText(transform.position + Vector3.up * 2, "-" + num);
    }

    //增加经验
    public void addExp(int exp)
    {
        this.exp += exp;
        //如果经验值达到升级条件
        if(this.exp > 200)
        {
            //升级
            level++;
            //显示升级效果
            Instantiate(levelUpPre, transform.position, Quaternion.identity);
            //显示升级文字
            UIManager.instance.showFloatingText(transform.position + Vector3.up * 2, "Level Up!");
            //经验值清零
            this.exp = 0;
            //更新血量
            hp = maxHp;
            //更新血量条
            UIManager.instance.setPlayerHp((float)hp / maxHp);
        }
    }
    //恢复生命
    public void heal(int value)
    {
        hp += value;
        if(hp > maxHp)
        {
            hp = maxHp;
        }
        //更新血量条
        UIManager.instance.setPlayerHp((float)hp / maxHp);
    }
    void Awake()
    {
        instance = this;
        hp = 10;
    }
    void Update()
    {
        //累加时间
        timer += Time.deltaTime;
        //每0.5秒执行一次
        if(timer > 0.5f)
        {
            timer = 0;
            //如果血量小于等于0
            if(hp < maxHp)
            {
                //恢复1点生命
                heal(1);
            }
        }
    }
}
