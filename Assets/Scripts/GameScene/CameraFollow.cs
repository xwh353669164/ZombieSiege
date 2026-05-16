using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    [Header("摄像机相对目标对象偏移位置")]
    public Vector3 offsetPos;
    [Header("看向位置的y偏移值")]
    public float bodyHeight;

    public float moveSpeed;
    public float rotateSpeed;

    //摄像机要得到的目标位置
    private Vector3 cameraTargetPos;
    //摄像机要得到的目标角度
    private Quaternion cameraTargetRotation;

    void LateUpdate()
    {
        if (target == null) return;

        //根据跟随目标的位置，设置摄像机目标位置
        cameraTargetPos = target.position 
                        + target.right * offsetPos.x 
                        + Vector3.up * offsetPos.y 
                        + target.forward * offsetPos.z;
        //运用线性插值运算，实现由快到慢摄像机跟随移动
        this.transform.position = Vector3.Lerp(this.transform.position, cameraTargetPos, moveSpeed * Time.deltaTime);
        
        //根据跟随目标的旋转，设置摄像机目标角度
        cameraTargetRotation = Quaternion.LookRotation(target.position + Vector3.up * bodyHeight - this.transform.position);
        //运用球面线性插值运算，实现由快到慢摄像机跟随旋转
        this.transform.rotation = Quaternion.Slerp(this.transform.rotation,cameraTargetRotation, rotateSpeed * Time.deltaTime);
    }

    /// <summary>
    /// 设置跟随目标
    /// </summary>
    /// <param name="player">玩家位置</param>
    public void SetTarget(Transform player)
    {
        target = player;
    }
}
