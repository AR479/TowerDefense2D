using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    private List<GameObject> poolList;
    // Start is called before the first frame update
    void Start()
    {
        CreatePool();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void CreatePool()
    {
        poolList = new List<GameObject>();
        for (int i = 0; i < 5; i++)
        {
            CreateObject();
        }
    }

    private GameObject CreateObject()
    {
        GameObject obj = Instantiate(prefab, transform);
        obj.SetActive(false);
        poolList.Add(obj);
        return obj;
    }

    public GameObject GetObject()
    {
        foreach(GameObject obj in poolList)
        {
            if (!obj.activeSelf)
            {
                return obj;
            }          
        }
        return CreateObject();
    }
}
