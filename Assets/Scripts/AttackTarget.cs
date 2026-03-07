using UnityEngine;

public abstract class AttackTarget : MonoBehaviour
{
    public int hp;

    abstract public void takeDamage(int damage);
    virtual public void heal(int value)
    { 
        hp += value;
    }
}