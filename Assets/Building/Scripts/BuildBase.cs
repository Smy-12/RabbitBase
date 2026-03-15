using UnityEngine;

public class BuildBase : AttackTarget
{
    public override void takeDamage(int damage)
    {
        hp -= damage;
        if (hp <= 0)
        {
            //触发死亡事件
           DestroyBuild();
        }
    }
    public override void heal(int value)
    {
        hp += value;
        if (hp > maxHp)
        {
            hp = maxHp;
        }
    }
    //销毁建筑
    private void DestroyBuild()
    {
        Destroy(gameObject);
    }
}
