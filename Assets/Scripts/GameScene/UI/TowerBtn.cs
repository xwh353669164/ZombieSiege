using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 组合控件，便于造塔
/// </summary>
public class TowerBtn : MonoBehaviour
{
    public Text txtTip;
    public Image imgPic;
    public Text txtMoney;

    public void InitInfo(int id,string inputStr)
    {
        TowerInfo info = GameDataMgr.Instance.towerInfoList[id - 1];
        txtTip.text = inputStr;
        imgPic.sprite = Resources.Load<Sprite>(info.imgRes);
        if(GameLevelMgr.Instance.player.money >= info.money)
        {
            txtMoney.text = "￥ " + info.money;
        }
        else
        {
            txtMoney.text = "金钱不足";
        }
    }
}
