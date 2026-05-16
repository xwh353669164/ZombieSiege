using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TowerObject : MonoBehaviour
{
    public Transform head;
    public Transform gunPoint;

    private TowerInfo towerInfo;

    private MonsterObject targetObj;
    private Vector3 monsterPos;
    private List<MonsterObject> targetObjs;

    private float nowTime;

    /// <summary>
    /// 初始化塔数据
    /// </summary>
    /// <param name="info"></param>
    public void InitInfo(TowerInfo info)
    {
        towerInfo = info;
    }

    // Update is called once per frame
    void Update()
    {
        //单体攻击
        if (towerInfo.type == 1)
        {
            //当没有目标，或怪物死亡，或目标超出距离，都要重新寻找目标
            if (targetObj == null || targetObj.isDead || Vector3.Distance(this.transform.position,targetObj.transform.position) > towerInfo.atkRange)
            {
                targetObj = GameLevelMgr.Instance.FindMonster(this.transform.position,towerInfo.atkRange);
            }
            if (targetObj == null) return;//若直接用else，在找到目标时不能立即进行攻击，还需要等下一个update帧

            monsterPos = targetObj.transform.position;
            monsterPos.y = head.position.y;
            //炮台旋转
            head.rotation = Quaternion.Slerp(head.rotation, Quaternion.LookRotation(monsterPos - head.position), towerInfo.roundSpeed * Time.deltaTime);

            if (Vector3.Angle(head.forward, monsterPos - head.position) < 8 && Time.time - nowTime >= towerInfo.offsetTime)
            {
                targetObj.Wound(towerInfo.atk);

                PlaySoundAndEff(towerInfo,gunPoint);

                nowTime = Time.time;
            }
        }
        else//群体攻击
        {
            targetObjs = GameLevelMgr.Instance.FindMonsters(this.transform.position, towerInfo.atkRange);

            if(targetObjs.Count > 0 && Time.time - nowTime >= towerInfo.offsetTime)
            {
                PlaySoundAndEff(towerInfo,gunPoint);

                for(int i = 0; i < targetObjs.Count; i++)
                {
                    targetObjs[i].Wound(towerInfo.atk);
                }

                nowTime = Time.time;
            }
        }
    }

    /// <summary>
    /// 播放音效和特效
    /// </summary>
    /// <param name="Info">塔信息</param>
    /// <param name="Point">炮口位置</param>
    private void PlaySoundAndEff(TowerInfo Info,Transform Point)
    {
        //播放音效
        MusicMgr.GetInstance().PlaySound(Info.sound);
        //播放特效
        PoolMgr.GetInstance().GetObj(Info.eff,(effObj) =>
        {
            effObj.transform.position = Point.position;
            effObj.transform.rotation = Point.rotation;

            StartCoroutine(PushObj(effObj, Info.eff));
        });
    }

    // 回收协程
    private IEnumerator PushObj(GameObject obj, string poolName)
    {
        yield return new WaitForSeconds(0.2f);
    
        if (obj != null)
        {
            PoolMgr.GetInstance().PushObj(poolName, obj);
        }
    }
}
