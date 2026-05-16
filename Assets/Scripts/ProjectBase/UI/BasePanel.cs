using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 面板基类，控制淡入淡出以及初始化
/// </summary>
public abstract class BasePanel : MonoBehaviour
{
    //专门用于控制面板透明度的组件
    private CanvasGroup canvasGroup;
    //淡入淡出的速度
    private float alphaSpeed = 10f;

    //控制现在是淡入还是淡出
    private bool isShow = false;

    //当隐藏完毕后做的事件
    private UnityAction hideCallBack = null;

    protected virtual void Awake()
    {
        canvasGroup = this.GetComponent<CanvasGroup>();
        if(canvasGroup == null)
        {
            canvasGroup.AddComponent<CanvasGroup>();
        }
    }

    protected virtual void Start()
    {
        Init();
    }
    /// <summary>
    /// 强制子类注册控件事件
    /// </summary>
    public abstract void Init();

    protected virtual void Update()
    {
        if (isShow && canvasGroup.alpha != 1)
        {
            canvasGroup.alpha += alphaSpeed * Time.deltaTime;
            if(canvasGroup.alpha >= 1)
                canvasGroup.alpha = 1;
        }
        else if (!isShow && canvasGroup.alpha != 0)
        {
            canvasGroup.alpha -= alphaSpeed * Time.deltaTime;
            if(canvasGroup.alpha <= 0)
            {
                canvasGroup.alpha = 0;

                hideCallBack?.Invoke();
            }
        }
    }
    /// <summary>
    /// 显示自己做的逻辑，淡入
    /// </summary>
    public virtual void ShowMe()
    {
        canvasGroup.alpha = 0;
        isShow = true;
    }
    /// <summary>
    /// 关闭自己做的逻辑，淡出
    /// </summary>
    public virtual void HideMe( UnityAction callBack )
    {
        canvasGroup.alpha = 1;
        isShow = false;

        hideCallBack = callBack;
    }
}