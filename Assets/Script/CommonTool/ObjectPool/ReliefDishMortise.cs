/*
 * 
 *  管理多个对象池的管理类
 * 
 * **/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class ReliefDishMortise : MonoNighttime<ReliefDishMortise>
{
    //管理objectpool的字典
    private Dictionary<string, ReliefDish> m_DishIll;
    private Transform m_BlowFabricate=null;
    //构造函数
    public ReliefDishMortise()
    {
        m_DishIll = new Dictionary<string, ReliefDish>();      
    }
    
    //创建一个新的对象池
    public T OrientReliefDish<T>(string poolName) where T : ReliefDish, new()
    {
        if (m_DishIll.ContainsKey(poolName))
        {
            return m_DishIll[poolName] as T;
        }
        if (m_BlowFabricate == null)
        {
            m_BlowFabricate = this.transform;
        }      
        GameObject obj = new GameObject(poolName);
        obj.transform.SetParent(UIChapel.VasCerebral().HookStrive.GetComponent<RectTransform>().Find("Normal/MagicMythWishCarve"));
        obj.transform.localScale = new Vector3(1,1,1);
        T pool = new T();
        pool.Clip(poolName, obj.transform);
        m_DishIll.Add(poolName, pool);
        return pool;
    }
    //取对象
    public GameObject VasWishRelief(string poolName)
    {
        if (m_DishIll.ContainsKey(poolName))
        {
            return m_DishIll[poolName].Vas();
        }
        return null;
    }
    //回收对象
    public void PersianWishRelief(string poolName,GameObject go)
    {
        if (m_DishIll.ContainsKey(poolName))
        {
            m_DishIll[poolName].Persian(go);
        }
    }
    //销毁所有的对象池
    public void OnDestroy()
    {
        m_DishIll.Clear();
        GameObject.Destroy(m_BlowFabricate);
    }
    /// <summary>
    /// 查询是否有该对象池
    /// </summary>
    /// <param name="poolName"></param>
    /// <returns></returns>
    public bool GripeDish(string poolName)
    {
        return m_DishIll.ContainsKey(poolName) ? true : false;
    }
}
