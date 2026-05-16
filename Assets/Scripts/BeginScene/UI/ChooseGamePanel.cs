using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChooseGamePanel : BasePanel
{
    public Button btnClose;
    public Button btnSingle;
    public Button btnOnline;
    public override void Init()
    {
        btnClose.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<ChooseGamePanel>();
            UIManager.Instance.ShowPanel<BeginPanel>();
        });
        btnSingle.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<ChooseGamePanel>();
            //播放摄像机动画完成后，展示选角面板
            Camera.main.transform.GetComponent<CameraAnimator>().TurnLeft(() =>
            {
                UIManager.Instance.ShowPanel<ChooseHeroPanel>();
            });
        });
    }
}
