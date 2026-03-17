using UnityEngine;

public class Wall : MonoBehaviour
{
    public Hex hexA;
    public Hex hexB;

    public void Init(Hex a, Hex b)
    {
        hexA = a;
        hexB = b;
    }
}