using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BeginPanel : BasePanel
{
    public Button btnStart;
    public Button btnSetting;
    public Button btnAbout;
    public Button btnQuit;

    public override void Init()
    {
        btnStart.onClick.AddListener(() =>
        {
            //隐藏自己
            UIManager.Instance.HidePanel<BeginPanel>();
            UIManager.Instance.ShowPanel<ChooseGamePanel>();
        });

        btnSetting.onClick.AddListener(() =>
        {
            //设置面板
            UIManager.Instance.ShowPanel<SettingPanel>();
        });

        btnAbout.onClick.AddListener(() =>
        {
            //介绍面板
            UIManager.Instance.ShowPanel<AboutPanel>();
        });

        btnQuit.onClick.AddListener(() =>
        {
            //退出游戏
            Application.Quit();
        });

        ///播放背景音乐
        MusicMgr.GetInstance().PlayBkMusic("BKMusic");
    }
}
