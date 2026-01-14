using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkateHookMortise : MonoBehaviour
{
    public static SkateHookMortise instance;



    private void Awake()
    {
        instance = this;

    }



    public void HighClip()
    {
        FixTossThe.instance.NoMortise.SetActive(true);

        bool isNewPlayer = !PlayerPrefs.HasKey(CLegacy.Up_MeHerRancho + "Bool") || ShipCoalMortise.VasMain(CLegacy.Up_MeHerRancho);


        WalingClipMortise.Instance.ClipWalingCoal(isNewPlayer);
        if (isNewPlayer)
        {
            // 新用户
            ShipCoalMortise.YewMain(CLegacy.Up_MeHerRancho, false);
            //新用户默认点击次数十次
            ShipCoalMortise.YewLag(CLegacy.Up_WindBasin, FixTossThe.instance.WishCoal.SpinRecoverTime.MaxSpinCount);
            ShipCoalMortise.YewMain(CLegacy.Up_LampWindFinal, false);
            SlotMiniDataManager.VasCerebral().SetCurrentTimestamp();
        }
        ShipCoalMortise.YewMain(CLegacy.Up_WindCrook, false);

        RaiseThe.VasCerebral().WorkOx(RaiseCold.SceneMusic.Sound_Quick7_Bgm);

        WeftSpineDepict.VasCerebral().RapeSpine("1001");

        SlotDataManager.instance.SlotDataMgrInit();
        ///新slot 
        SlotMiniDataManager.VasCerebral().MiniDataInit();
        Application.targetFrameRate = 60;
        //UIChapel.GetInstance().ShowUIForms(nameof(MagicMythWishCarve));
        UIChapel.VasCerebral().LowaUICajun(nameof(MythWishCarve));
        //UIChapel.GetInstance().ShowUIForms(nameof(MythStintMythCarve)); 
        /*SlotMiniDataManager.GetInstance().CheckBonusTimeThreeDays();
        UIChapel.GetInstance().ShowUIForms(nameof(MythStintStarkCarve));*/
        //UIChapel.GetInstance().ShowUIForms(nameof(SlotLuckyWheelPanel));

    }

    public bool FactorPotBee()
    {
#if UNITY_IPHONE
        //通过设备型号判断是否刘海屏
        if (SystemInfo.deviceModel.Contains("iPhone3,1") || SystemInfo.deviceModel.Contains("iPhone3,2") || SystemInfo.deviceModel.Contains("iPhone3,3")
            || SystemInfo.deviceModel.Contains("iPhone4,1") || SystemInfo.deviceModel.Contains("iPhone5,1") || SystemInfo.deviceModel.Contains("iPhone5,2")
            || SystemInfo.deviceModel.Contains("iPhone5,3") || SystemInfo.deviceModel.Contains("iPhone5,4") || SystemInfo.deviceModel.Contains("iPhone6,1")
            || SystemInfo.deviceModel.Contains("iPhone6,2") || SystemInfo.deviceModel.Contains("iPhone7,2") || SystemInfo.deviceModel.Contains("iPhone7,1")
            || SystemInfo.deviceModel.Contains("iPhone8,1") || SystemInfo.deviceModel.Contains("iPhone8,2") || SystemInfo.deviceModel.Contains("iPhone8,3")
            || SystemInfo.deviceModel.Contains("iPhone8,4") || SystemInfo.deviceModel.Contains("iPhone9,1") || SystemInfo.deviceModel.Contains("iPhone9,2")
            || SystemInfo.deviceModel.Contains("iPhone9,3") || SystemInfo.deviceModel.Contains("iPhone9,4") || SystemInfo.deviceModel.Contains("iPhone10,1")
            || SystemInfo.deviceModel.Contains("iPhone10,2") || SystemInfo.deviceModel.Contains("iPhone10,4") || SystemInfo.deviceModel.Contains("iPhone10,5")
            || SystemInfo.deviceModel.Contains("iPhone12,8") || SystemInfo.deviceModel.Contains("iPhone14,6"))
        {
            return false;
        }
        else
        {
            return true;
        }
        //通过屏幕比例判断是否刘海屏
        if ((float)Screen.width / Screen.height > 2)
        {
            return true;
        }
#endif
        return false;
    }


    public void YewUrgent(Transform target, float x = 0, float y = -45)
    {
#if UNITY_IPHONE
        //if (JudgetLiuHai())
        //{
        //    Debug.Log("IPhone Adapta>>>");
        //    RectTransform rect = target.GetComponent<RectTransform>();
        //    Vector2 anPos = rect.anchoredPosition;
        //    anPos.x += x;
        //    anPos.y += y;
        //    rect.anchoredPosition = anPos;
        //}
#endif
    }

    //切前后台也需要检测屏蔽 防止游戏中途更改手机状态
    private void OnApplicationFocus(bool focusStatus)
    {
        if (focusStatus)
            SyntaxNail.AndroidAlphaNaive();
    }

}

