using UnityEngine;

public abstract class AttackTarget : MonoBehaviour
{
    public int hp;
    public int maxHp;
    abstract public void takeDamage(int damage);
    virtual public void heal(int value)
    { 
        hp += value;
        if(hp > maxHp)
        {
            hp = maxHp;
        }
    }
}