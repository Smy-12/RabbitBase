using UnityEngine;

public class BuildBase : MonoBehaviour
{
    //当前血量
    protected int hp;
    //最大血量
    protected int maxHp;

    //受到伤害
    public void TakeDamage(int damage)
    {
        hp -= damage;
        if (hp <= 0)
        {
            //触发死亡事件
           DestroyBuild();
        }
    }
    //销毁建筑
    private void DestroyBuild()
    {
        Destroy(gameObject);
    }
}
