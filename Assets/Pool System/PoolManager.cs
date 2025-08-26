using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolManager : Singleton<PoolManager>
{
    public List<Pool> bunnyPools;

    public List<Pool> archerPools;

    public Dictionary<GameObject, Pool> poolDict;

    private void Start()
    {
        poolDict = new Dictionary<GameObject, Pool>();
        Initialize(bunnyPools);
        Initialize(archerPools);
    }

    void Initialize(List<Pool> pools)
    {
        foreach(var pool in pools)
        {
        #if UNITY_EDITOR
            if (poolDict.ContainsKey(pool.Prefab))
            {
                Debug.LogError("重复加入一样的pool!prefab:" + pool.poolName);
                continue;
            }
        #endif

            poolDict.Add(pool.Prefab, pool);

            Transform poolParent= new GameObject("Pool:" + pool.poolName).transform;

            poolParent.parent = this.transform;
            pool.Initialize(poolParent);
        }
    }

    public GameObject PoolGet(GameObject prefab)
    {
#if UNITY_EDITOR
        if (!poolDict.ContainsKey(prefab))
        {
            Debug.LogError("Pool Manager counld Not Find Prefab" + prefab.name);

            return null;
        }
#endif
        return poolDict[prefab].PrepareObject();
    }

}
