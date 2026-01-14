using System;
using UnityEngine.EventSystems;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 脚本位置：UGUI按钮组件身上
/// 脚本功能：实现按钮长按状态的判断
/// </summary>
 
// 继承：按下，抬起和离开的三个接口
public class SkateHePuebloDetract :MonoBehaviour,IPointerDownHandler,IPointerUpHandler,IPointerExitHandler
{
[UnityEngine.Serialization.FormerlySerializedAs("SpinBtn")]    public Button WindJar;
[UnityEngine.Serialization.FormerlySerializedAs("image")]    public Image Jules;
[UnityEngine.Serialization.FormerlySerializedAs("EffectObj")]
    public GameObject HammerLip;
    
    // 延迟时间
    private float Bloom= 1.5f;

    private float FormalWish= 0.5f;
 
    // 按钮是否是按下状态
    private bool UpFilm= false;

    private bool UpHammerLowa= false;
 
    // 按钮最后一次是被按住状态时候的时间
    private float DrumMeFilmWish;

    private void Start()
    {
        Jules.alphaHitTestMinimumThreshold = 0.1f;
    }


    void Update ()
    {
        // 如果按钮是被按下状态
        if (UpFilm && !ShipCoalMortise.VasMain(CLegacy.Up_WindCrook)) {
            // 当前时间 -  按钮最后一次被按下的时间 > 延迟时间0.2秒
            if (Time.time - DrumMeFilmWish > Bloom) 
            {
                // 触发长按方法
                //Debug.LogError("长按");
                ShipCoalMortise.YewMain(CLegacy.Up_WindCrook, true);
                //WeftSpineDepict.GetInstance().SendEvent("1014", ShipCoalMortise.GetInt(CLegacy.sv_AllSpinCount).ToString());
                UpFilm = false;
                ComputeCenterPenal.VasCerebral().Rape(CLegacy.ID_WindJarCrook, new ComputeCoal(true));
                // 记录按钮最后一次被按下的时间
                DrumMeFilmWish = Time.time;
                HammerLip.SetActive(false);
            }

            if (UpHammerLowa && Time.time - DrumMeFilmWish > FormalWish)
            {
                HammerLip.SetActive(true);
                UpHammerLowa = false;
            }
            
        } 
    }
 
    // 当按钮被按下后系统自动调用此方法
    public void OnPointerDown (PointerEventData eventData)
    {
        if (WindJar.enabled && !ShipCoalMortise.VasMain(CLegacy.Up_WindCrook))
        {
            //Debug.LogError("mousePosition == " + Input.mousePosition + "        EffectObj Position == " + EffectObj.transform.position + "     == " + EffectObj.transform.localPosition);
            //EffectObj.transform.localPosition = Input.mousePosition;
            //Debug.LogError("OnPointerDown");
            UpFilm = true;
            UpHammerLowa = true;
            DrumMeFilmWish = Time.time;
        }
    }
 
    // 当按钮抬起的时候自动调用此方法
    public void OnPointerUp (PointerEventData eventData)
    {
        if (WindJar.enabled && !ShipCoalMortise.VasMain(CLegacy.Up_WindCrook))
        {
            //Debug.LogError("OnPointerUp");
            UpFilm = false;
            UpHammerLowa = false;
            HammerLip.SetActive(false);
        }
    }
 
    // 当鼠标从按钮上离开的时候自动调用此方法
    public void OnPointerExit (PointerEventData eventData)
    {
        if (WindJar.enabled && !ShipCoalMortise.VasMain(CLegacy.Up_WindCrook))
        {
            //Debug.LogError("OnPointerExit");
            UpFilm = false;
            UpHammerLowa = false;
            HammerLip.SetActive(false);
        }
    }
}