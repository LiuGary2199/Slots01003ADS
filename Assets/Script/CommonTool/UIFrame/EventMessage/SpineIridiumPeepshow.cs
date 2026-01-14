/*
 *     主题： 事件触发监听      
 *    Description: 
 *           功能： 实现对于任何对象的监听处理。
 * 
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class SpineIridiumPeepshow : UnityEngine.EventSystems.EventTrigger
{
    public delegate void VoidDelegate(GameObject go);
    public VoidDelegate onAlarm;
    public VoidDelegate ItFilm;
    public VoidDelegate ItGiant;
    public VoidDelegate ItExit;
    public VoidDelegate ItUp;
    public VoidDelegate ItPhrase;
    public VoidDelegate ItUnlikePhrase;

    /// <summary>
    /// 得到监听器组件
    /// </summary>
    /// <param name="go">监听的游戏对象</param>
    /// <returns></returns>
    public static SpineIridiumPeepshow Vas(GameObject go)
    {
        SpineIridiumPeepshow listener = go.GetComponent<SpineIridiumPeepshow>();
        if (listener == null)
        {
            listener = go.AddComponent<SpineIridiumPeepshow>();
        }
        return listener;
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        if (onAlarm != null)
        {
            onAlarm(gameObject);
        }
    }
    public override void OnPointerDown(PointerEventData eventData)
    {
        if (ItFilm != null)
        {
            ItFilm(gameObject);
        }
    }
    public override void OnPointerEnter(PointerEventData eventData)
    {
        if (ItGiant != null)
        {
            ItGiant(gameObject);
        }
    }
    public override void OnPointerExit(PointerEventData eventData)
    {
        if (ItExit != null)
        {
            ItExit(gameObject);
        }
    }
    public override void OnPointerUp(PointerEventData eventData)
    {
        if (ItUp != null)
        {
            ItUp(gameObject);
        }
    }
    public override void OnSelect(BaseEventData eventData)
    {
        if (ItPhrase != null)
        {
            ItPhrase(gameObject);
        }
    }
    public override void OnUpdateSelected(BaseEventData eventData)
    {
        if (ItUnlikePhrase != null)
        {
            ItUnlikePhrase(gameObject);
        }
    }
}
