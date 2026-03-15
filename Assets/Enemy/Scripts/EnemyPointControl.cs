using System.Collections.Generic;
using UnityEngine;

public class EnemyPointControl : MonoBehaviour
{
    //近战敌人预制体
    public GameObject Enemy1Pre;
    //远程敌人预制体
    public GameObject Enemy2Pre;
    //维护所有近战敌人
    private List<Enemy1Controller> Enemy1List = new List<Enemy1Controller>();
    //维护所有远程敌人
    private List<Enemy2Controller> Enemy2List = new List<Enemy2Controller>();
    //维护所有敌人
    private List<EnemyBase> EnemyList = new List<EnemyBase>();

    //生成敌人
}
