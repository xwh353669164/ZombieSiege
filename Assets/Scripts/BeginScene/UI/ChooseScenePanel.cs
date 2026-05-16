using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChooseScenePanel : BasePanel
{
    public Image imgScene;
    public Text txtName;
    public Button btnLeft;
    public Button btnRight;
    public Button btnBack;
    public Button btnStart;

    private int nowSceneIndex = 0;
    private SceneInfo nowSceneInfo;

    public override void Init()
    {
        btnLeft.onClick.AddListener(() =>
        {
            nowSceneIndex--;
            if(nowSceneIndex < 0)
            {
                nowSceneIndex = GameDataMgr.Instance.sceneInfoList.Count - 1;
            }

            UpdateScene();
        });

        btnRight.onClick.AddListener(() =>
        {
            nowSceneIndex++;
            if(nowSceneIndex >= GameDataMgr.Instance.sceneInfoList.Count)
            {
                nowSceneIndex = 0;
            }

            UpdateScene();
        });

        btnBack.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<ChooseScenePanel>();

            UIManager.Instance.ShowPanel<ChooseHeroPanel>();
        });

        btnStart.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<ChooseScenePanel>();
            //切换场景(为了保证切换场景结束时再执行其他逻辑，使用异步加载)
            AsyncOperation ao = SceneManager.LoadSceneAsync(nowSceneInfo.sceneName);
            //关卡初始化
            ao.completed += (obj) =>
            {
                GameLevelMgr.Instance.InitInfo(nowSceneInfo);     
            };
            UIManager.Instance.ShowPanel<GamePanel>();
        });

        UpdateScene();
    }

    private void UpdateScene()
    {
        nowSceneInfo = GameDataMgr.Instance.sceneInfoList[nowSceneIndex];

        imgScene.sprite = Resources.Load<Sprite>(nowSceneInfo.imgRes);

        txtName.text = "名称：" + nowSceneInfo.name + "\n" + "初始金币：" + nowSceneInfo.money + "\n" + "描述：" + nowSceneInfo.tips;
    }
}
