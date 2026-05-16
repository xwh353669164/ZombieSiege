using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ExitPanel : BasePanel
{
    public Button btnClose;
    public Button btnEnsure;
    public override void Init()
    {
        btnClose.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<ExitPanel>();
        });

        btnEnsure.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<GamePanel>();
            UIManager.Instance.HidePanel<ExitPanel>();
            GameLevelMgr.Instance.ClearInfo();
            SceneManager.LoadScene("BeginScene");
            UIManager.Instance.ShowPanel<BeginPanel>();
        });
    }
}
