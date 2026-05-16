using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerEff : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(PushObj());
    }

    public IEnumerator PushObj()
    {
        yield return new WaitForSeconds(0.2f);
        PoolMgr.GetInstance().PushObj("TowerEff", gameObject);
    }
}
