using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ChooseHeroPanel : BasePanel
{
    public Image ProfilePanel;
    public Text txtMoney;
    public Text txtName;
    public Text txtUnlock;
    public Text txtSuccess;
    public Text txtFail;
    public Text txtATK;
    public Text txtProfile;
    public Button btnLeft;
    public Button btnRight;
    public Button btnBack;
    public Button btnStart;
    public Button btnUnlock;
    public Button btnProfile;
    public Button btnEnsure;

    //英雄预设体需要创建在的位置
    private Transform rolePos;
    
    //现在选中的英雄索引
    private int nowRoleIndex = 0;
    private GameObject nowRole;
    private RoleInfo nowRoleInfo;

    //实现渐入渐出
    private float fadeDuration = 0.5f;
    private float displayDuration = 1f;

    public override void Init()
    {
        rolePos = GameObject.Find("RolePos").transform;

        txtMoney.text = GameDataMgr.Instance.playerData.haveMoney.ToString();

        btnLeft.onClick.AddListener(() =>
        {
            nowRoleIndex--;
            if(nowRoleIndex < 0)
            {
                nowRoleIndex = GameDataMgr.Instance.roleInfoList.Count - 1;
            }
            //显示角色建模和其他相关数据
            ShowRole();
        });

        btnRight.onClick.AddListener(() =>
        {
            nowRoleIndex++;
            if(nowRoleIndex >= GameDataMgr.Instance.roleInfoList.Count)
            {
                nowRoleIndex = 0;
            }
            //显示角色建模和其他相关数据
            ShowRole();
        });

        btnBack.onClick.AddListener(() =>
        {
            if (nowRole != null)
            {
                Destroy(nowRole);
                nowRole = null;
            }
            UIManager.Instance.HidePanel<ChooseHeroPanel>();

            Camera.main.gameObject.GetComponent<CameraAnimator>().TurnRight(() =>
            {
                UIManager.Instance.ShowPanel<BeginPanel>();
            });
        });

        btnStart.onClick.AddListener(() =>
        {
            if (nowRole != null)
            {
                Destroy(nowRole);
                nowRole = null;
            }
            GameDataMgr.Instance.nowSelRole = nowRoleInfo;

            UIManager.Instance.HidePanel<ChooseHeroPanel>();

            UIManager.Instance.ShowPanel<ChooseScenePanel>();
        });

        btnUnlock.onClick.AddListener(() =>
        {
            PlayerData playerData = GameDataMgr.Instance.playerData;
            if (playerData.haveMoney - nowRoleInfo.lockMoney >= 0)
            {
                playerData.haveMoney -= nowRoleInfo.lockMoney;
                txtMoney.text = playerData.haveMoney.ToString();
                playerData.buyRoleList.Add(nowRoleIndex);
                GameDataMgr.Instance.SavePlayerData();

                UpdateUnlock();

                //购买成功提示
                ShowMessageWithTween(txtSuccess);
            }
            else
            {
                //余额不足提示
                ShowMessageWithTween(txtFail);
            }
        });

        btnProfile.onClick.AddListener(() =>
        {
            ProfilePanel.gameObject.SetActive(true);
            txtATK.text = "攻击：" + nowRoleInfo.atk.ToString();
            txtProfile.text = "简介：" + nowRoleInfo.profile;
        });

        btnEnsure.onClick.AddListener(() =>
        {
            ProfilePanel.gameObject.SetActive(false);
        });

        ShowRole();
    }

    /// <summary>
    /// 显示角色和更改其他相关数据
    /// </summary>
    private void ShowRole()
    {
        if(nowRole != null)
        {
            Destroy(nowRole);
            nowRole = null;
        }
        //得到当前要显示角色的数据
        nowRoleInfo = GameDataMgr.Instance.roleInfoList[nowRoleIndex];
        //更改面板上的信息
        txtName.text = nowRoleInfo.tips;
        //实例化模型，并记录当前的角色对象
        nowRole = ResMgr.GetInstance().Load<GameObject>(nowRoleInfo.res,rolePos);
        Destroy(nowRole.GetComponent<PlayerObject>());
        UpdateUnlock();
    }

    /// <summary>
    /// 更新按钮显示
    /// </summary>
    private void UpdateUnlock()
    {
        if (GameDataMgr.Instance.playerData.buyRoleList.Contains(nowRoleIndex))
        {
            btnUnlock.gameObject.SetActive(false);
            btnStart.gameObject.SetActive(true);
        }
        else
        {
            btnUnlock.gameObject.SetActive(true);
            txtUnlock.text = "￥" + nowRoleInfo.lockMoney;
            btnStart.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// 使用DOTween实现渐入渐出
    /// </summary>
    /// <param name="messageText">传入的文本</param>
    private void ShowMessageWithTween(Text messageText)
    {
        messageText.gameObject.SetActive(true);

        Sequence sequence = DOTween.Sequence();
        sequence.Append(messageText.DOFade(1f, fadeDuration)); // 渐入
        sequence.AppendInterval(displayDuration); // 等待
        sequence.Append(messageText.DOFade(0f, fadeDuration)); // 渐出
        sequence.OnComplete(() => messageText.gameObject.SetActive(false)); // 完成后隐藏
    }
}