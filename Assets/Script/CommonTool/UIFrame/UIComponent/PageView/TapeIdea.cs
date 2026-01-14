/**
 * 
 * 左右滑动的页面视图
 * 
 * ***/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

public class TapeIdea : MonoBehaviour,IBeginDragHandler,IEndDragHandler
{
[UnityEngine.Serialization.FormerlySerializedAs("rect")]    //scrollview
    public ScrollRect Ling;
    //求出每页的临界角，页索引从0开始
    List<float> HotStay= new List<float>();
[UnityEngine.Serialization.FormerlySerializedAs("isDrag")]    //是否拖拽结束
    public bool UpFree= false;
    bool stopGush= true;
    //滑动的起始坐标  
    float SproutAutomobile= 0;
    float AssetFreeAutomobile;
    float startTime = 0f;
[UnityEngine.Serialization.FormerlySerializedAs("smooting")]    //滑动速度  
    public float Forceful= 1f;
[UnityEngine.Serialization.FormerlySerializedAs("sensitivity")]    public float Nutritional= 0.3f;
[UnityEngine.Serialization.FormerlySerializedAs("OnPageChange")]    //页面改变
    public Action<int> HeTapeLatter;
    //当前页面下标
    int CranialTapeReign= -1;
    void Start()
    {
        Ling = this.GetComponent<ScrollRect>();
        float horizontalLength = Ling.content.rect.width - this.GetComponent<RectTransform>().rect.width;
        HotStay.Add(0);
        for(int i = 1; i < Ling.content.childCount - 1; i++)
        {
            HotStay.Add(GetComponent<RectTransform>().rect.width * i / horizontalLength);
        }
        HotStay.Add(1);
    }

    
    void Update()
    {
        if(!UpFree && !stopGush)
        {
            startTime += Time.deltaTime;
            float t = startTime * Forceful;
            Ling.horizontalNormalizedPosition = Mathf.Lerp(Ling.horizontalNormalizedPosition, SproutAutomobile, t);
            if (t >= 1)
            {
                stopGush = true;
            }
        }
        
    }
    /// <summary>
    /// 设置页面的index下标
    /// </summary>
    /// <param name="index"></param>
    void YewTapeReign(int index)
    {
        if (CranialTapeReign != index)
        {
            CranialTapeReign = index;
            if (HeTapeLatter != null)
            {
                HeTapeLatter(index);
            }
        }
    }
    /// <summary>
    /// 开始拖拽
    /// </summary>
    /// <param name="eventData"></param>
    public void OnBeginDrag(PointerEventData eventData)
    {
        UpFree = true;
        AssetFreeAutomobile = Ling.horizontalNormalizedPosition;
    }
    /// <summary>
    /// 拖拽结束
    /// </summary>
    /// <param name="eventData"></param>
    public void OnEndDrag(PointerEventData eventData)
    {
        float HotX= Ling.horizontalNormalizedPosition;
        HotX += ((HotX - AssetFreeAutomobile) * Nutritional);
        HotX = HotX < 1 ? HotX : 1;
        HotX = HotX > 0 ? HotX : 0;
        int index = 0;
        float offset = Mathf.Abs(HotStay[index] - HotX);
        for(int i = 0; i < HotStay.Count; i++)
        {
            float temp = Mathf.Abs(HotStay[i] - HotX);
            if (temp < offset)
            {
                index = i;
                offset = temp;
            }
        }
        YewTapeReign(index);
        SproutAutomobile = HotStay[index];
        UpFree = false;
        startTime = 0f;
        stopGush = false;
    }
}
