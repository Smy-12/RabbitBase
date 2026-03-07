using UnityEngine;
using UnityEngine.UI;
public enum GoodsType
{
    wood,//木材
    stone,//石头
    firewood,//火药
    food,//食物
    labor//人力
}
public  class GoodsBase : MonoBehaviour
{
    //物资数量
    protected int counts = 0;
    //物资类型
    protected GoodsType type;
    //接收源图像
    public Sprite floatingUISprite;
    //添加物资
    public void addGoods(int count, Vector3 pos)
    {
        counts += count;
        UIManager.instance.showFloatingUI(pos, floatingUISprite, "+" + count);
        GoodCountUI.instance.setText(type, counts);
    }
    //使用物资
    public void useGoods(int count)
    {
        counts -= count;
    }
}
