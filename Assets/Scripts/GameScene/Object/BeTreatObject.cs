using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class BeTreatObject : MonoBehaviour
{
    public Transform target;//AI锁定攻击的丧尸目标

    private Animator animator;
    private NavMeshAgent agent;

    private int atk = 30;
    private int atkNum = 5;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        //出生后检测距离内的丧尸
        FindMonster();
    }

    // Update is called once per frame
    void Update()
    {
        if(target == null)
        {
            FindMonster();
            return;
        }

        //将怪物的位置设为终点
        agent.SetDestination(target.position);

        //根据代理速度 决定动画是否跑步
        animator.SetBool("Run", agent.velocity != Vector3.zero);

        //攻击
        if (Vector3.Distance(this.transform.position, target.position) < 2 && atkNum > 0)
        {
            animator.SetTrigger("Fire");
        }

        if (atkNum <= 0)
        {
            Destroy(this.gameObject);
        }
    }
    
    /// <summary>
    /// 检测范围内的僵尸，只获得其中一只丧尸的目标
    /// </summary>
    public void FindMonster()
    {
        Collider[] colliders = Physics.OverlapSphere(this.transform.position + this.transform.up, 5, 1 << LayerMask.NameToLayer("Monster"));
        for(int i = 0; i < colliders.Length; i++)
        {
            target = colliders[i].transform;
            break;
        }
    }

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

        atkNum--;
    }
}
