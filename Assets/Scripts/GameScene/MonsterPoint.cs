using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterPoint : MonoBehaviour
{
    [Header("共有多少波怪物")]
    public int waveNum;
    [Header("每波有多少只怪物")]
    public int monsterNumOneWave;
    //记录当前波剩余怪物数量
    private int nowNum;
    [Header("怪物ID")]
    public List<int> monsterIDs;
    //记录当前波创建怪物的ID
    private int nowID;
    [Header("单只怪物创建间隔时间")]
    public float createOffsetTime;
    [Header("每波间隔时间")]
    public float delayTime;
    [Header("第一波怪物创建间隔时间")]
    public float firstDelayTime;

    private GameObject Monster;

    // Start is called before the first frame update
    void Start()
    {
        Monster = GameObject.Find("Monster");
        GameLevelMgr.Instance.AddMonsterPoint(this);
        GameLevelMgr.Instance.InitWaveNum(waveNum);
        StartCoroutine(CreateMonster());
    }

    /// <summary>
    /// 创建怪物
    /// </summary>
    IEnumerator CreateMonster()
    {
        //等待最开始的间隔时间
        yield return new WaitForSeconds(firstDelayTime);

        //根据波数创建怪物
        while (waveNum != 0)
        {
            nowNum = monsterNumOneWave;
            //创建怪物
            while(nowNum != 0)
            {
                nowID = monsterIDs[Random.Range(0, monsterIDs.Count)];//TODO:测试每次创建的怪物都不一样，后期为了维护关卡难度不同，换成每波的怪物固定
                MonsterInfo monsterinfo = GameDataMgr.Instance.monsterInfoList[nowID-1];
                
                GameObject monster = Instantiate(Resources.Load<GameObject>(monsterinfo.res), this.transform.position, Quaternion.identity);
                monster.transform.SetParent(Monster.transform,false);
                MonsterObject monsterObj = monster.AddComponent<MonsterObject>();
                monsterObj.InitInfo(monsterinfo);

                GameLevelMgr.Instance.AddMonster(monsterObj);

                nowNum--;
                yield return new WaitForSeconds(createOffsetTime);
            }
            waveNum--;
            GameLevelMgr.Instance.ChangeNowWaveNum(1);
            yield return new WaitForSeconds(delayTime);
        }
    }

    /// <summary>
    /// 是否出怪结束
    /// </summary>
    public bool CheckOver()
    {
        return nowNum == 0 && waveNum == 0;
    }
}
