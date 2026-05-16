using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainTowerObject : MonoBehaviour
{
    private int nowHp;
    private int maxHp;
    private bool isDead;

    private static MainTowerObject instance;
    public static MainTowerObject Instance => instance;

    private void Awake()
    {
        instance = this;
    }

    //更新血量
    public void UpdateHP(int nowHP,int maxHP)
    {
        this.nowHp = nowHP;
        this.maxHp = maxHP;

        UIManager.Instance.GetPanel<GamePanel>().UpdateHp(nowHP, maxHP);
    }

    //受伤
    public void Wound(int dmg)
    {
        if(isDead) return;

        nowHp -= dmg;
        if(nowHp <= 0 )
        {
            nowHp = 0;
            isDead = true;
            //游戏结束
            GameOverPanel gameOverPanel = UIManager.Instance.ShowPanel<GameOverPanel>();
            gameOverPanel.InitInfo((int)(GameLevelMgr.Instance.player.money * 0.5f),false);
        }

        UpdateHP(nowHp, maxHp);
    }

    private void OnDestroy()
    {
        instance = null;
    }
}
