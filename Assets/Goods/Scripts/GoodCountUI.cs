using UnityEngine;
using UnityEditor.UI;
using UnityEngine.UI;
public class GoodCountUI : MonoBehaviour
{
    public static GoodCountUI instance;
    //资源文本
    public Text woodText;
    public Text stoneText;
    public Text laborText;
    public Text foodText;
    public Text firewoodText;

    void Awake()
    {
        instance = this;
    }
    public void setText(GoodsType type, int count)
    {
        switch (type)
        {
            case GoodsType.wood:
                woodText.text = count.ToString();
                break;
            case GoodsType.stone:
                stoneText.text = count.ToString();
                break;
            case GoodsType.labor:
                laborText.text = count.ToString();
                break;
            case GoodsType.food:
                foodText.text = count.ToString();
                break;
            case GoodsType.firewood:
                firewoodText.text = count.ToString();
                break;
        }
    }

}
