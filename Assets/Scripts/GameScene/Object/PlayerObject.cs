using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerObject : MonoBehaviour
{
    private PlayerController playerController;
    private Animator animator;
    private CharacterController characterController;

    //玩家初始属性
    private int atk;
    public int money;

    public Transform gunPoint;//持枪对象才有的开火点

    //控制移动相关
    private Vector2 moveVector;
    private float onWalk;
    private float rotateSpeed = 5f; // 旋转速度
    private Vector2 mouseDelta; // 记录鼠标移动量

    public bool cursorLocked = true;   // 当前是否锁定

    private void Awake()
    {
        playerController = new PlayerController();
        animator = GetComponent<Animator>();
        characterController = GetComponent<CharacterController>();
        if(characterController == null)
            characterController = gameObject.AddComponent<CharacterController>();
    }
    private void OnEnable()
    {
        playerController.PlayerNormal.Enable();
        playerController.PlayerNormal.Roll.performed += Roll;
        playerController.PlayerNormal.Fire.performed += Fire;
        playerController.PlayerNormal.Stop.performed += Stop;
        playerController.PlayerNormal.CreatTower1.performed += CreatTower1;
        playerController.PlayerNormal.CreatTower2.performed += CreatTower2;
        playerController.PlayerNormal.CreatTower3.performed += CreatTower3;
        playerController.PlayerNormal.UpgradeTower.performed += UpgradeTower;
    }

    private void OnDisable()
    {
        playerController.PlayerNormal.Disable();
        playerController.PlayerNormal.Roll.performed -= Roll;
        playerController.PlayerNormal.Fire.performed -= Fire;
        playerController.PlayerNormal.Stop.performed -= Stop;
        playerController.PlayerNormal.CreatTower1.performed -= CreatTower1;
        playerController.PlayerNormal.CreatTower2.performed -= CreatTower2;
        playerController.PlayerNormal.CreatTower3.performed -= CreatTower3;
        playerController.PlayerNormal.UpgradeTower.performed -= UpgradeTower;
    }

    void Update()
    {
        moveVector = playerController.PlayerNormal.Move.ReadValue<Vector2>();
        animator.SetFloat("Vspeed", moveVector.y);
        animator.SetFloat("Hspeed", moveVector.x);
        onWalk = playerController.PlayerNormal.Walk.ReadValue<float>();
        animator.SetLayerWeight(1, onWalk);

        // 使用鼠标移动量（delta）
        mouseDelta = Mouse.current.delta.ReadValue();
        // 鼠标移动量不受屏幕边界限制，可以持续旋转
        if (mouseDelta.x != 0)
            this.transform.Rotate(Vector3.up, mouseDelta.x * rotateSpeed * Time.deltaTime);
    }
    
    /// <summary>
    /// 初始玩家信息的方法
    /// </summary>
    /// <param name="atk"></param>
    /// <param name="money"></param>
    public void InitPlayerInfo(int atk,int money)
    {
        this.atk = atk;
        this.money = money;
        UpdateMoney();
    }

    /// <summary>
    /// 专门用来处理扳手攻击的伤害检测事件
    /// </summary>
    public void SpannerEvent()
    {
        //进行伤害检测
        Collider[] colliders = Physics.OverlapSphere(this.transform.position + this.transform.forward + this.transform.up, 1, 1 << LayerMask.NameToLayer("Monster"));
        //播放音效
        MusicMgr.GetInstance().PlaySound("Spanner");

        for (int i = 0; i < colliders.Length; i++)
        {
            //得到碰撞到的怪物脚本 让其受伤
            MonsterObject monster = colliders[i].gameObject.GetComponent<MonsterObject>();
            if (monster != null)
            {
                monster.Wound(atk);
            }
        }
    }
    /// <summary>
    /// 专门用来处理刀攻击的伤害检测事件
    /// </summary>
    public void KnifeEvent()
    {
        //进行伤害检测
        Collider[] colliders = Physics.OverlapSphere(this.transform.position + this.transform.forward + this.transform.up, 1, 1 << LayerMask.NameToLayer("Monster"));

        MusicMgr.GetInstance().PlaySound("Knife");

        for (int i = 0; i < colliders.Length; i++)
        {
            //得到碰撞到的怪物脚本 让其受伤
            MonsterObject monster = colliders[i].gameObject.GetComponent<MonsterObject>();
            if (monster != null)
            {
                monster.Wound(atk);
            }
        }
    }

    /// <summary>
    /// 专门用来处理医疗兵的伤害检测事件
    /// </summary>
    public void TreatEvent()
    {
        Collider[] colliders = Physics.OverlapSphere(this.transform.position + this.transform.forward + this.transform.up, 2, 1 << LayerMask.NameToLayer("Monster"));

        MusicMgr.GetInstance().PlaySound("Treat");

        for (int i = 0; i < colliders.Length; i++)
        {
            MonsterObject monster = colliders[i].gameObject.GetComponent<MonsterObject>();
            if (monster != null)
            {
                //播放特效
                GameObject effObj = Instantiate(Resources.Load<GameObject>(GameDataMgr.Instance.nowSelRole.hitEff));
                effObj.transform.position = colliders[i].transform.position;
                Destroy(effObj,1);

                monster.BeTreated();
                //一次只能治疗一名丧尸
                break;
            }
        }
    }

    /// <summary>
    /// 专门用来处理枪攻击的伤害检测事件
    /// </summary>
    public void ShootEvent()
    {
        RaycastHit[] hits = Physics.RaycastAll(gunPoint.position, this.transform.forward, 1000, 1 << LayerMask.NameToLayer("Monster"));
        //播放音效
        MusicMgr.GetInstance().PlaySound("Gun");

        for (int i = 0; i < hits.Length; i++)
        {
            MonsterObject monster = hits[i].collider.gameObject.GetComponent<MonsterObject>();
            if (monster != null)
            {
                //播放特效
                GameObject effObj = Instantiate(Resources.Load<GameObject>(GameDataMgr.Instance.nowSelRole.hitEff));
                effObj.transform.position = hits[i].point;
                Destroy(effObj, 1);

                monster.Wound(atk);
                //子弹不能穿透，所以一次只能攻击到一个
                break;
            }
        }
    }
    //public void ShootEvent()
    //{
    //    const float maxDist = 1000f;
    //    int layerMask = 1 << LayerMask.NameToLayer("Monster");

    //    Ray ray = new Ray(gunPoint.position, gunPoint.forward);
    //    RaycastHit[] hits = Physics.RaycastAll(ray, maxDist, layerMask);

    //    // 画整条射线（白色）
    //    Debug.DrawRay(ray.origin, ray.direction * maxDist, Color.white, 1f);

    //    GameDataMgr.Instance.PlaySound("Music/Gun");

    //    for (int i = 0; i < hits.Length; ++i)
    //    {
    //        MonsterObject monster = hits[i].collider.GetComponent<MonsterObject>();
    //        if (monster)
    //        {
    //            monster.Wound(atk);
    //            break;   // 不穿透
    //        }
    //    }
    //}

    //钱变化逻辑
    public void UpdateMoney()
    {
        UIManager.Instance.GetPanel<GamePanel>().UpdateMoney(money);
    }
    /// <summary>
    /// 加钱的方法
    /// </summary>
    /// <param name="money"></param>
    public void AddMoney(int money)
    {
        this.money += money;
        UpdateMoney();
    }

    private void Roll(InputAction.CallbackContext context)
    {
        animator.SetTrigger("Roll");
    }
    private void Fire(InputAction.CallbackContext context)
    {
        animator.SetTrigger("Fire");
    }
    private void Stop(InputAction.CallbackContext context)
    {
        cursorLocked = !cursorLocked;

        if (cursorLocked)
        {
            // 重新锁定
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = false;
        }
        else
        {
            // 解锁并显示
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
    private void CreatTower1(InputAction.CallbackContext context)
    {
        var panel = UIManager.Instance.GetPanel<GamePanel>();
        // 没选中任何塔点，或者 Bot 面板没激活，或者塔位已被占用 
        if (panel.nowSelTowerPoint == null || !panel.Bot.gameObject.activeSelf || panel.nowSelTowerPoint.nowTowerInfo != null)
            return;

        panel.nowSelTowerPoint.CreateTower(panel.nowSelTowerPoint.chooseIDs[0]);
    }
    private void CreatTower2(InputAction.CallbackContext context)
    {
        var panel = UIManager.Instance.GetPanel<GamePanel>();
        // 没选中任何塔点，或者 Bot 面板没激活，或者塔位已被占用 
        if (panel.nowSelTowerPoint == null || !panel.Bot.gameObject.activeSelf || panel.nowSelTowerPoint.nowTowerInfo != null)
            return;

        panel.nowSelTowerPoint.CreateTower(panel.nowSelTowerPoint.chooseIDs[1]);
    }
    private void CreatTower3(InputAction.CallbackContext context)
    {
        var panel = UIManager.Instance.GetPanel<GamePanel>();
        // 没选中任何塔点，或者 Bot 面板没激活，或者塔位已被占用 
        if (panel.nowSelTowerPoint == null || !panel.Bot.gameObject.activeSelf || panel.nowSelTowerPoint.nowTowerInfo != null)
            return;

        panel.nowSelTowerPoint.CreateTower(panel.nowSelTowerPoint.chooseIDs[2]);
    }
    private void UpgradeTower(InputAction.CallbackContext context)
    {
        var panel = UIManager.Instance.GetPanel<GamePanel>();
        // 没选中任何塔点，或者 Bot 面板没激活，或者塔位未建造塔 
        if (panel.nowSelTowerPoint == null || !panel.Bot.gameObject.activeSelf || panel.nowSelTowerPoint.nowTowerInfo == null)
            return;

        panel.nowSelTowerPoint.CreateTower(panel.nowSelTowerPoint.nowTowerInfo.next);
    }
}
