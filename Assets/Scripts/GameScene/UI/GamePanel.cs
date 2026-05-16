using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class GamePanel : BasePanel
{
    public Image imgHp;
    public Text txtHp;
    public Text txtNumberInfo;
    public Text txtMoneyInfo;
    public Button btnBack;
    public GameObject Bot;
    public List<TowerBtn> TowerBtnList;

    public TowerPoint nowSelTowerPoint;
    public override void Init()
    {
        btnBack.onClick.AddListener(() =>
        {
            UIManager.Instance.ShowPanel<ExitPanel>();
        });
        
        Bot.gameObject.SetActive(false);

        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = false;
    }

    /// <summary>
    /// 更新血量UI
    /// </summary>
    /// <param name="nowHp">当前血量</param>
    /// <param name="maxHp">最大血量</param>
    public void UpdateHp(float nowHp,float maxHp)
    {
        imgHp.fillAmount = nowHp/maxHp;
        txtHp.text = nowHp + "/" + maxHp;
    }

    /// <summary>
    /// 更新波数显示
    /// </summary>
    /// <param name="nowNumber">当前波数</param>
    /// <param name="maxNumber">最大波数</param>
    public void UpdateNumber(int nowNumber,int maxNumber)
    {
        txtNumberInfo.text = nowNumber + "/" + maxNumber;
    }

    /// <summary>
    /// 更新金币显示
    /// </summary>
    /// <param name="nowMoney">当前金币</param>
    public void UpdateMoney(int nowMoney)
    {
        txtMoneyInfo.text = nowMoney.ToString();
    }

    public override void HideMe(UnityAction callBack)
    {
        base.HideMe(callBack);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    /// <summary>
    /// 更新当前选中造塔点界面的变化
    /// </summary>
    /// <param name="towerPoint"></param>
    public void UpdateSelTower(TowerPoint towerPoint)
    {
        if(towerPoint == null)//证明不是造塔点
        {
            Bot.gameObject.SetActive(false);
        }
        else
        {
            Bot.gameObject.SetActive(true);

            nowSelTowerPoint = towerPoint;

            if (nowSelTowerPoint.nowTowerInfo == null)//为空代表此点没有塔
            {
                for (int i = 0; i < TowerBtnList.Count; i++)
                {
                    TowerBtnList[i].gameObject.SetActive(true);
                    TowerBtnList[i].InitInfo(nowSelTowerPoint.chooseIDs[i], "数字键" + (i + 1));
                }
            }
            else//不为空代表塔可以升级
            {
                if (nowSelTowerPoint.nowTowerInfo.next == 0) return;//等级最大，则并不显示
                for (int i = 0; i < TowerBtnList.Count; i++)
                {
                    TowerBtnList[i].gameObject.SetActive(false);
                }
                TowerBtnList[1].gameObject.SetActive(true);//只显示中间的
                TowerBtnList[1].InitInfo(nowSelTowerPoint.nowTowerInfo.next, "空格键");
            }
        }    
    }
}
