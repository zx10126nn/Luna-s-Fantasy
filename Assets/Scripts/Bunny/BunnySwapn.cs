using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class BunnySwapn : MonoBehaviour
{
    public GameObject bunnyPrefab;
    public float spawnInteravl;
    public float spawnTime;

    //public int countAll;
    //public int countActive;
    //public int countInactive;

    //private ObjectPool<GameObject> pool;

    private void Awake()
    {
        //pool = new ObjectPool<GameObject>(createFunc, actionOnGet, actionOnRelease, actionOnDestroy, true, 3, 10);
    }

    //private GameObject createFunc()
    //{
    //    var  obj = Instantiate(bunnyPrefab, this.transform);
    //    obj.GetComponent<Bunny>().pool = pool;
    //    return obj;
    //}

    //private void actionOnGet(GameObject obj)
    //{
    //    obj.SetActive(true);
    //}

    //private void actionOnRelease(GameObject obj)
    //{
    //    obj.SetActive(false);
    //}

    //private void actionOnDestroy(GameObject obj)
    //{
    //    Destroy(obj);
    //}

    // Update is called once per frame
    void Update()
    {
        //countAll=pool.CountAll;
        //countActive=pool.CountActive;
        //countInactive=pool.CountInactive;

        spawnTime += Time.deltaTime;
        if (spawnTime >= spawnInteravl)
        {
            spawnTime -= spawnInteravl;
            Spawn();
        }
    }

    private void Spawn()
    {
        //GameObject tmp=pool.Get();
        var tmp = PoolManager.Instance.PoolGet(bunnyPrefab);
        tmp.transform.position = this.transform.position;
        //tmp.GetComponent<Rigidbody2D>().velocity=Vector2.zero;
    }
}
