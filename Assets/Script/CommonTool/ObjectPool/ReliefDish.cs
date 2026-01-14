/*
 *   管理对象的池子
 * 
 * **/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReliefDish 
{
    private Queue<GameObject> m_DishSeedy;
    //池子名称
    private string m_DishHoof;
    //父物体
    protected Transform m_Violin;
    //缓存对象的预制体
    private GameObject Breeze;
    //最大容量
    private int m_AgoBasin;
    //默认最大容量
    protected const int m_DeserveAgoBasin= 20;
    public GameObject Weakly    {
        get => Breeze;set { Breeze = value;  }
    }
    //构造函数初始化
    public ReliefDish()
    {
        m_AgoBasin = m_DeserveAgoBasin;
        m_DishSeedy = new Queue<GameObject>();
    }
    //初始化
    public virtual void Clip(string poolName,Transform transform)
    {
        m_DishHoof = poolName;
        m_Violin = transform;
    }
    //取对象
    public virtual GameObject Vas()
    {
        GameObject obj;
        if (m_DishSeedy.Count > 0)
        {
            obj = m_DishSeedy.Dequeue();
        }
        else
        {
            obj = GameObject.Instantiate<GameObject>(Breeze);
            obj.transform.SetParent(m_Violin);
            obj.GetComponent<RectTransform>().localScale = new Vector3(0.6f, 0.6f, 0.6f);
            obj.SetActive(false);
        }
        obj.SetActive(true);
        return obj;
    }
    //回收对象
    public virtual void Persian(GameObject obj)
    {
        if (m_DishSeedy.Contains(obj)) return;
        if (m_DishSeedy.Count >= m_AgoBasin)
        {
            GameObject.Destroy(obj);
        }
        else
        {
            m_DishSeedy.Enqueue(obj);
            obj.SetActive(false);
        }
    }
    /// <summary>
    /// 回收所有激活的对象
    /// </summary>
    public virtual void PersianAll()
    {
        Transform[] child = m_Violin.GetComponentsInChildren<Transform>();
        foreach (Transform item in child)
        {
            if (item == m_Violin)
            {
                continue;
            }
            
            if (item.gameObject.activeSelf)
            {
                Persian(item.gameObject);
            }
        }
    }
    //销毁
    public virtual void Secrecy()
    {
        m_DishSeedy.Clear();
    }
}
