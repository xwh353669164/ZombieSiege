using System.Collections;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

public class GameDataMgr
{
    private static GameDataMgr instance = new GameDataMgr();
    public static GameDataMgr Instance => instance;

    public RoleInfo nowSelRole;

    //音效相关数据
    public MusicData musicData;
    private string musicPath = Application.persistentDataPath + "/MusicData.json";//持久化，可读可写

    //玩家相关数据
    public PlayerData playerData;
    private string playerPath = Application.persistentDataPath + "/PlayerData.json";

    //角色相关数据
    public List<RoleInfo> roleInfoList;
    private string rolePath = Application.streamingAssetsPath + "/RoleInfo.json";//运行时，只读

    //场景相关数据
    public List<SceneInfo> sceneInfoList;
    private string scenePath = Application.streamingAssetsPath + "/SceneInfo.json";

    //怪物相关数据
    public List<MonsterInfo> monsterInfoList;
    private string monsterPath = Application.streamingAssetsPath + "/MonsterInfo.json"; 

    //塔相关数据
    public List<TowerInfo> towerInfoList;
    private string towerPath = Application.streamingAssetsPath + "/TowerInfo.json";

    private GameDataMgr()
    {
        //初始化音乐数据
        if (File.Exists(musicPath))
            musicData = JsonConvert.DeserializeObject<MusicData>(File.ReadAllText(musicPath));
        else
        {
            musicData = new MusicData();
            SaveMusicData();
        }
        //初始化玩家数据
        if (File.Exists(playerPath)) 
            playerData = JsonConvert.DeserializeObject<PlayerData>(File.ReadAllText(playerPath));
        else
        {
            playerData = new PlayerData();
            SavePlayerData();
        }
        //读取角色数据
        roleInfoList = JsonConvert.DeserializeObject<List<RoleInfo>>(File.ReadAllText(rolePath));
        //读取场景数据
        sceneInfoList = JsonConvert.DeserializeObject<List<SceneInfo>>(File.ReadAllText(scenePath));
        //读取怪物数据
        monsterInfoList = JsonConvert.DeserializeObject<List<MonsterInfo>>(File.ReadAllText(monsterPath));
        //读取塔数据
        towerInfoList = JsonConvert.DeserializeObject<List<TowerInfo>>(File.ReadAllText(towerPath));
    }

    /// <summary>
    /// 存储音乐数据
    /// </summary>
    public void SaveMusicData()
    {
        File.WriteAllText(musicPath, JsonConvert.SerializeObject(musicData));
    }
    /// <summary>
    /// 存储玩家数据
    /// </summary>
    public void SavePlayerData()
    {
        File.WriteAllText(playerPath,JsonConvert.SerializeObject(playerData));
    }
}
