using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingPanel : BasePanel
{
    public Button btnClose;
    public Toggle togMusic;
    public Toggle togSound;
    public Slider sliderMusic;
    public Slider sliderSound;

    public override void Init()
    {
        //初始化面板显示内容
        MusicData data = GameDataMgr.Instance.musicData;
        //初始化开关控件的状态
        togMusic.isOn = data.musicOpen;
        togSound.isOn = data.soundOpen;
        //初始化滑动条的状态
        sliderMusic.value = data.musicValue;
        sliderSound.value = data.soundValue;

        btnClose.onClick.AddListener(() =>
        {
            //为了节约性能，只有关闭面板才会记录数据
            GameDataMgr.Instance.SaveMusicData();

            //关闭面板
            UIManager.Instance.HidePanel<SettingPanel>();
        });

        togMusic.onValueChanged.AddListener((v) =>
        {
            //让背景音乐进行开关
            MusicMgr.GetInstance().SetBkMusicOpen(v);
            //记录音量开关的数据
            GameDataMgr.Instance.musicData.musicOpen = v;
        });

        togSound.onValueChanged.AddListener((v) =>
        {
            // 让音效进行开关
            MusicMgr.GetInstance().SetSoundOpen(v);
            //记录音效开关的数据
            GameDataMgr.Instance.musicData.soundOpen = v;
        });

        sliderMusic.onValueChanged.AddListener((v) =>
        {
            //让背景音乐大小改变
            MusicMgr.GetInstance().ChangeBKValue(v);
            //记录音量大小的数据
            GameDataMgr.Instance.musicData.musicValue = v;
        });

        sliderSound.onValueChanged.AddListener((v) =>
        {
            // 让音效大小改变
            MusicMgr.GetInstance().ChangeSoundValue(v);
            //记录音效大小的数据
            GameDataMgr.Instance.musicData.soundValue = v;
        });
    }
}
