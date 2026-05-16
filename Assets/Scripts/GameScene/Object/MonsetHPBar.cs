using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsetHPBar : MonoBehaviour
{
    public Transform HPBar;
    public Transform HP;

    void LateUpdate()
    {
        // 让 HPBar 始终朝向主摄像机
        if (Camera.main != null && HPBar != null)
        {
            HPBar.forward = -Camera.main.transform.forward;
        }
    }

    // 更新怪物的血条
    public void UpdateHP(int nowHP, int maxHP)
    {
        if (HP != null)
        {
            HP.localScale = new Vector3(nowHP * 1.0f / maxHP, 1, 1);
        }
    }
}