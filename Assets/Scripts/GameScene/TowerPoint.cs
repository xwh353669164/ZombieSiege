using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerPoint : MonoBehaviour
{
    //造塔点关联的塔对象
    private GameObject towerObj = null;
    //造塔点关联的塔的数据
    public TowerInfo nowTowerInfo = null;
    //初始可造塔的ID
    public List<int> chooseIDs;

    public void CreateTower(int id)
    {
        TowerInfo info = GameDataMgr.Instance.towerInfoList[id - 1];
        if(GameLevelMgr.Instance.player.money < info.money)
            return;

        GameLevelMgr.Instance.player.AddMoney(-info.money);

        if(towerObj != null)
        {
            Destroy(towerObj);
            towerObj = null;
        }

        towerObj = ResMgr.GetInstance().Load<GameObject>(info.res);
        towerObj.transform.position = this.transform.position;
        towerObj.GetComponent<TowerObject>().InitInfo(info);

        nowTowerInfo = info;

        if(nowTowerInfo.next != 0)
        {
            UIManager.Instance.GetPanel<GamePanel>().UpdateSelTower(this);
        }
        else
        {
            UIManager.Instance.GetPanel<GamePanel>().UpdateSelTower(null);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        UIManager.Instance.GetPanel<GamePanel>().UpdateSelTower(this);
    }

    private void OnTriggerExit(Collider other)
    {
        UIManager.Instance.GetPanel<GamePanel>().UpdateSelTower(null);
    }
}
