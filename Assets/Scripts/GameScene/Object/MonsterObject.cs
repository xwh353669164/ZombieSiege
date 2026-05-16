using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MonsterObject : MonoBehaviour
{
    private Animator animator;
    private NavMeshAgent agent;
    //怪物数据
    private MonsterInfo monsterInfo;
    //当前血量
    private int nowHp;
    private int maxHp;
    //怪物是否死亡
    public bool isDead = false;
    //上一次攻击的时间
    private float frontTime;
    //获取血条脚本
    public MonsetHPBar HPBar;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        HPBar = GetComponent<MonsetHPBar>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead) return;

        //根据代理速度 决定动画是否跑步
        animator.SetBool("Run", agent.velocity != Vector3.zero);
        //攻击
        if(Vector3.Distance(this.transform.position, MainTowerObject.Instance.transform.position) < 5 && (Time.time - frontTime >= monsterInfo.atkOffst))
        {
            //记录此次攻击的时间
            frontTime = Time.time;
            animator.SetTrigger("Atk");
        }
    }

    //初始化
    public void InitInfo(MonsterInfo info)
    {
        monsterInfo = info;
        animator.runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>(info.animator);
        nowHp = info.hp;
        maxHp = info.hp;
        agent.speed = agent.acceleration = info.moveSpeed;//让速度和加速度一样，可以保持匀速运动
        agent.angularSpeed = info.roundSpeed;
    }
    //受伤
    public void Wound(int dmg)
    {
        if(isDead) return;

        nowHp -= dmg;
        animator.SetTrigger("Wound");

        if(nowHp <= 0)
        {
            //死亡
            Dead();
            HPBar.UpdateHP(0, maxHp);
        }
        else
        {
            HPBar.UpdateHP(nowHp, maxHp);
            //播放受伤音效
            MusicMgr.GetInstance().PlaySound("Wound");
        }
    }
    //被治疗
    public void BeTreated()
    {
        //播放死亡音效
        MusicMgr.GetInstance().PlaySound("dead");
        //被治疗丧尸，会删除自身预设体，创建新的预设体，并添加AI攻击脚本
        GameObject obj = Instantiate(Resources.Load<GameObject>("role/scout"),this.transform.position,this.transform.rotation);
        GameLevelMgr.Instance.ChangeMoney(200);
        DeadEvent();
    }
    //死亡
    public void Dead()
    {
        isDead = true;
        agent.isStopped = true;
        animator.SetBool("Dead", true);
        //播放死亡音效
        MusicMgr.GetInstance().PlaySound("dead");
        //玩家加钱--通过关卡管理类 管理游戏中的对象 来让玩家加钱
        GameLevelMgr.Instance.ChangeMoney(monsterInfo.money);
    }
    //死亡动画播放完毕，移除对象
    public void DeadEvent()
    {
        GameLevelMgr.Instance.RemoveMonster(this);
        Destroy(this.gameObject);

        //怪物死亡检测是否胜利
        if (GameLevelMgr.Instance.CheckWin())
        {
            GameOverPanel gameOverPanel = UIManager.Instance.ShowPanel<GameOverPanel>();
            gameOverPanel.InitInfo(GameLevelMgr.Instance.player.money * 2, true);
        }
    }
    //出生动画播放完毕，进行移动
    public void BornEvent()
    {
        //移动-寻路组件
        agent.SetDestination(MainTowerObject.Instance.transform.position);
        //播放移动动画
        animator.SetBool("Run", true);
    }
    //伤害检测
    public void AtkEvent()
    {
        Collider[] colliders = Physics.OverlapSphere(this.transform.position + this.transform.forward + this.transform.up, 1, 1 << LayerMask.NameToLayer("MainTower"));
        //播放音效
        MusicMgr.GetInstance().PlaySound("Eat");
        for (int i = 0; i < colliders.Length; i++)
        {
            if(MainTowerObject.Instance.gameObject == colliders[i].gameObject)
            {
                //让保护区受到伤害
                MainTowerObject.Instance.Wound(monsterInfo.atk);
            }
        }
    }
}
