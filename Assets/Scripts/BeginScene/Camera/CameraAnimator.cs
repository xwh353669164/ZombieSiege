using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CameraAnimator : MonoBehaviour
{
    private Animator animator;
    private UnityAction overAction;
    private void Awake()
    {
        animator = this.GetComponent<Animator>();
    }

    public void TurnLeft(UnityAction action)
    {
        animator.SetTrigger("Left");
        overAction = action;
    }
    public void TurnRight(UnityAction action)
    {
        animator.SetTrigger("Right");
        overAction = action;
    }

    //在动画结束时加上关键帧执行此代码，实现播放动画结束再显示面板
    public void PlayOver()
    {
        overAction?.Invoke();
        overAction = null;
    }
}
