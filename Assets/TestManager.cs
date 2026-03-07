using UnityEngine;

public class TestManager : MonoBehaviour
{
    public Vector3 homePos;
    void Start()
    {
        homePos = HomeController.instance.transform.position;
    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            Food.instance.addGoods(10, homePos);
        }
        if(Input.GetKeyDown(KeyCode.Alpha2))
        {
            Labor.instance.addGoods(10, homePos);
        }
        if(Input.GetKeyDown(KeyCode.Alpha3))
        {
            Wood.instance.addGoods(10, homePos);  
        }
        if(Input.GetKeyDown(KeyCode.Alpha4))
        {
            FireWood.instance.addGoods(10, homePos);
        }
        if(Input.GetKeyDown(KeyCode.Alpha5))
        {
            Stone.instance.addGoods(10, homePos);
        }
    }
}
