using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameLevelMgr
{
    private static GameLevelMgr instance = new GameLevelMgr();
    public static GameLevelMgr Instance => instance;
    private GameLevelMgr() { }

    public PlayerObject player;

    private List<MonsterPoint> points = new List<MonsterPoint>();
    //记录当前还有多少波怪物
    private int nowWaveNum = 0;
    //记录一共有多少波怪物
    private int maxWaveNum = 0;

    //记录当前场景上的怪物
    private List<MonsterObject> monsterList  = new List<MonsterObject>();

    public void InitInfo(SceneInfo sceneInfo)
    {
        //创建角色
        RoleInfo roleInfo = GameDataMgr.Instance.nowSelRole;
        //获取玩家出生位置
        Transform rolePos = GameObject.Find("RoleBornPos").transform;
        //实例化玩家预设体
        GameObject roleObj = ResMgr.GetInstance().Load<GameObject>(roleInfo.res, rolePos);
        player = roleObj.GetComponent<PlayerObject>();
        //初始化玩家基础属性
        player.InitPlayerInfo(roleInfo.atk, sceneInfo.money);
        //设置摄像机目标
        Camera.main.GetComponent<CameraFollow>().SetTarget(roleObj.transform);
        //初始化游戏数据
        MainTowerObject.Instance.UpdateHP(sceneInfo.towerHp, sceneInfo.towerHp);
        //播放音乐
        MusicMgr.GetInstance().PlayBkMusic("BKMusic");
    }

    public void AddMonsterPoint(MonsterPoint point)
    {
        points.Add(point);
    }

    /// <summary>
    /// 初始化面板怪物波数
    /// </summary>
    /// <param name="num"></param>
    public void InitWaveNum(int num)
    {
        maxWaveNum += num;
        nowWaveNum = maxWaveNum;
        UIManager.Instance.GetPanel<GamePanel>().UpdateNumber(nowWaveNum, maxWaveNum);
    }

    /// <summary>
    /// 更新面板显示怪物波数
    /// </summary>
    /// <param name="num"></param>
    public void ChangeNowWaveNum(int num)
    {
        nowWaveNum -= num;
        UIManager.Instance.GetPanel<GamePanel>().UpdateNumber(nowWaveNum, maxWaveNum);
    }

    /// <summary>
    /// 检测是否胜利
    /// </summary>
    public bool CheckWin()
    {
        for (int i = 0; i < points.Count; i++)
        {
            //只要有一个出怪点还没有出完怪，就代表没有胜利
            if (!points[i].CheckOver()) return false;
        }

        if (monsterList.Count > 0) return false;

        return true;
    }

    /// <summary>
    /// 添加怪物
    /// </summary>
    /// <param name="monster"></param>
    public void AddMonster(MonsterObject monster)
    {
        monsterList.Add(monster);
    }

    /// <summary>
    /// 删除怪物
    /// </summary>
    /// <param name="monster"></param>
    public void RemoveMonster(MonsterObject monster)
    {
        monsterList.Remove(monster);
    }

    /// <summary>
    /// 寻找范围内单只怪物
    /// </summary>
    public MonsterObject FindMonster(Vector3 pos,int range)
    {
        for(int i = 0; i < monsterList.Count; i++)
        {
            if (!monsterList[i].isDead && Vector3.Distance(pos, monsterList[i].transform.position) <= range)
            {
                return monsterList[i];
            }
        }
        return null;
    }
    /// <summary>
    /// 寻找范围内所有怪物
    /// </summary>
    /// <returns></returns>
    public List<MonsterObject> FindMonsters(Vector3 pos, int range)
    {
        List<MonsterObject> list = new List<MonsterObject>();
        for(int i = 0; i < monsterList.Count; i++)
        {
            if(Vector3.Distance(pos, monsterList[i].transform.position) <= range)
            {
                list.Add(monsterList[i]);
            }
        }
        return list;
    }

    /// <summary>
    /// 改变面板上的金币数量
    /// </summary>
    /// <param name="money"></param>
    public void ChangeMoney(int money)
    {
        player.AddMoney(money);
    }

    /// <summary>
    /// 清空关卡数据
    /// </summary>
    public void ClearInfo()
    {
        points.Clear();
        monsterList.Clear();
        nowWaveNum = maxWaveNum = 0;
        player = null;
    }
}
