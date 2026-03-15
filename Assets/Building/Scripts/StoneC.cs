using System.Collections.Generic;


public class StoneC : BuildBaseC
{
    //维护所有石头建筑
    public static List<StoneC> allStone = new List<StoneC>();
    void Awake()
    {
        goodsType = GoodsType.stone;
        allStone.Add(this);
    }
    ~StoneC()
    {
        allStone.Remove(this);
    }
}
