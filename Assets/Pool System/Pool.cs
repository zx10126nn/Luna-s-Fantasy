using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Pool
{
    [Header("所需组件和参数")]
    public string poolName;
    public GameObject Prefab => prefab;

    public GameObject prefab;

    public int poolSize = 10;

    public int poolMaxSize = 20;

    [Header("游戏动态参数")]
    private Queue<GameObject> queue;

    private Transform parent;
    public void Initialize(Transform parent)
    {
        queue = new Queue<GameObject>();
        this.parent = parent;

        for(var i = 0; i < poolSize; i++)
        {
            queue.Enqueue(Copy());
        }
    }

    private GameObject Copy()
    {
        var copy = GameObject.Instantiate<GameObject>(prefab,parent);
        copy.SetActive(false);
        return copy;
    }

    private GameObject AviableObject()
    {
        GameObject aviableObject = null;

        if (queue.Count > 0 && !queue.Peek().activeSelf)
        {
            aviableObject= queue.Dequeue();
        }
        else
        {
            aviableObject = Copy();
        }

        queue.Enqueue(aviableObject);

        return aviableObject;
    }

    public GameObject PrepareObject()
    {
        GameObject prepareObject = AviableObject();

        prepareObject.SetActive(true);

        return prepareObject;
    }

    public GameObject PrepareObject(Vector3 postion)
    {
        GameObject prepareObject = AviableObject();

        prepareObject.transform.position = postion;
        prepareObject.SetActive(true);

        return prepareObject;
    }

    public GameObject PrepareObject(Vector3 postion,Quaternion rotation)
    {
        GameObject prepareObject = AviableObject();

        prepareObject.transform.position = postion;
        prepareObject.transform.rotation = rotation;
        prepareObject.SetActive(true);

        return prepareObject;
    }

    public GameObject PrepareObject(Vector3 postion, Quaternion rotation,Vector3 localScale)
    {
        GameObject prepareObject = AviableObject();

        prepareObject.transform.position = postion;
        prepareObject.transform.rotation = rotation;
        prepareObject.transform.localScale = localScale;
        prepareObject.SetActive(true);

        return prepareObject;
    }

    //public void Return(GameObject gameObject)
    //{
    //    qu
    //}
}
