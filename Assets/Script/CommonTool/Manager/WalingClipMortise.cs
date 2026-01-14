using System;
using System.Collections;
using com.adjust.sdk;
using LitJson;
using UnityEngine;
using Random = UnityEngine.Random;

public class WalingClipMortise : MonoBehaviour
{
    public static WalingClipMortise Instance;
[UnityEngine.Serialization.FormerlySerializedAs("adjustID")]
    public string SeawayID;     // 由遇总的打包工具统一修改，无需手动配置

    //用户adjust 状态KEY
    private string sv_ADBeatClipCold= "sv_ADJustInitType";

    //adjust 时间戳
    private string Up_ADBeatWish= "sv_ADJustTime";

    //adjust行为计数器
    public int _CranialBasin{ get; private set; }

    public double _CranialNowhere{ get; private set; }

    double SeawayClipGoNowhere= 0;


    private void Awake()
    {
        Instance = this;
        ShipCoalMortise.YewIndium(Up_ADBeatWish, GainNail.Calcium().ToString());

#if UNITY_IOS
        ShipCoalMortise.YewIndium(sv_ADBeatClipCold, AdjustStatus.OpenAsAct.ToString());
        WalingClip();
#endif
    }

    private void Start()
    {
        _CranialBasin = 0;
    }


    void WalingClip()
    {
#if UNITY_EDITOR
        return;
#endif
        AdjustConfig adjustConfig = new AdjustConfig(SeawayID, AdjustEnvironment.Production, false);
        adjustConfig.setLogLevel(AdjustLogLevel.Verbose);
        adjustConfig.setSendInBackground(false);
        adjustConfig.setEventBufferingEnabled(false);
        adjustConfig.setLaunchDeferredDeeplink(true);
        Adjust.start(adjustConfig);

        StartCoroutine(ShipWalingSeep());
    }

    private IEnumerator ShipWalingSeep()
    {
        while (true)
        {
            string adjustAdid = Adjust.getAdid();
            if (string.IsNullOrEmpty(adjustAdid))
            {
                yield return new WaitForSeconds(1);
            }
            else
            {
                ShipCoalMortise.YewIndium(CLegacy.Up_WalingSeep, adjustAdid);
                FixTossThe.instance.RapeWalingSeep();
                yield break;
            }
        }
    }

    public string VasWalingSeep()
    {
        return ShipCoalMortise.VasIndium(CLegacy.Up_WalingSeep);
    }

    /// <summary>
    /// 获取adjust初始化状态
    /// </summary>
    /// <returns></returns>
    public string VasWalingRadial()
    {
        return ShipCoalMortise.VasIndium(sv_ADBeatClipCold);
    }

    /*
     *  API
     *  Adjust 初始化
     */
    public void ClipWalingCoal(bool isOldUser = false)
    {
#if UNITY_IOS
            return;
#endif
        // 如果后台配置的adjust_init_act_position <= 0，直接初始化
        if (string.IsNullOrEmpty(FixTossThe.instance.LegacyCoal.adjust_init_act_position) || int.Parse(FixTossThe.instance.LegacyCoal.adjust_init_act_position) <= 0)
        {
            ShipCoalMortise.YewIndium(sv_ADBeatClipCold, AdjustStatus.OpenAsAct.ToString());
        }
        print(" user init adjust by status :" + ShipCoalMortise.VasIndium(sv_ADBeatClipCold));
        //用户二次登录 根据标签初始化
        if (ShipCoalMortise.VasIndium(sv_ADBeatClipCold) == AdjustStatus.OldUser.ToString() || ShipCoalMortise.VasIndium(sv_ADBeatClipCold) == AdjustStatus.OpenAsAct.ToString())
        {
            print("second login  and  init adjust");
            WalingClip();
        }
    }



    /*
     * API
     *  记录行为累计次数
     *  @param2 打点参数
     */
    public void RotActBasin(string param2 = "")
    {
#if UNITY_IOS
            return;
#endif
        if (ShipCoalMortise.VasIndium(sv_ADBeatClipCold) != "") return;
        _CranialBasin++;
        print(" add up to :" + _CranialBasin);
        if (string.IsNullOrEmpty(FixTossThe.instance.LegacyCoal.adjust_init_act_position) || _CranialBasin == int.Parse(FixTossThe.instance.LegacyCoal.adjust_init_act_position))
        {
            LarkWalingHeJoy(param2);
        }
    }

    /// <summary>
    /// 记录广告行为累计次数，带广告收入
    /// </summary>
    /// <param name="countryCode"></param>
    /// <param name="revenue"></param>
    public void RotGoBasin(string countryCode, double revenue)
    {
#if UNITY_IOS
            return;
#endif
        //if (ShipCoalMortise.GetString(sv_ADJustInitType) != "") return;

        _CranialBasin++;
        _CranialNowhere += revenue;
        print(" Ads count: " + _CranialBasin + ", Revenue sum: " + _CranialNowhere);

        //如果后台有adjust_init_adrevenue数据 且 能找到匹配的countryCode，初始化adjustInitAdRevenue
        if (!string.IsNullOrEmpty(FixTossThe.instance.LegacyCoal.adjust_init_adrevenue))
        {
            JsonData jd = JsonMapper.ToObject(FixTossThe.instance.LegacyCoal.adjust_init_adrevenue);
            if (jd.ContainsKey(countryCode))
            {
                SeawayClipGoNowhere = double.Parse(jd[countryCode].ToString(), new System.Globalization.CultureInfo("en-US"));
            }
        }

        if (
            string.IsNullOrEmpty(FixTossThe.instance.LegacyCoal.adjust_init_act_position)                   //后台没有配置限制条件，直接走LoadAdjust
            || (_CranialBasin == int.Parse(FixTossThe.instance.LegacyCoal.adjust_init_act_position)         //累计广告次数满足adjust_init_act_position条件，且累计广告收入满足adjust_init_adrevenue条件，走LoadAdjust
                && _CranialNowhere >= SeawayClipGoNowhere)
        )
        {
            LarkWalingHeJoy();
        }
    }

    /*
     * API
     * 根据行为 初始化 adjust
     *  @param2 打点参数 
     */
    public void LarkWalingHeJoy(string param2 = "")
    {
        if (ShipCoalMortise.VasIndium(sv_ADBeatClipCold) != "") return;

        // 根据比例分流   adjust_init_rate_act  行为比例
        if (string.IsNullOrEmpty(FixTossThe.instance.LegacyCoal.adjust_init_rate_act) || int.Parse(FixTossThe.instance.LegacyCoal.adjust_init_rate_act) > Random.Range(0, 100))
        {
            print("user finish  act  and  init adjust");
            ShipCoalMortise.YewIndium(sv_ADBeatClipCold, AdjustStatus.OpenAsAct.ToString());
            WalingClip();

            // 上报点位 新用户达成 且 初始化
            WeftSpineDepict.VasCerebral().RapeSpine("1091", VasWalingWish(), param2);
        }
        else
        {
            print("user finish  act  and  not init adjust");
            ShipCoalMortise.YewIndium(sv_ADBeatClipCold, AdjustStatus.CloseAsAct.ToString());
            // 上报点位 新用户达成 且  不初始化
            WeftSpineDepict.VasCerebral().RapeSpine("1092", VasWalingWish(), param2);
        }
    }


    /*
     * API
     *  重置当前次数
     */
    public void SpearJoyBasin()
    {
        print("clear current ");
        _CranialBasin = 0;
    }


    // 获取启动时间
    private string VasWalingWish()
    {
        return GainNail.Calcium() - long.Parse(ShipCoalMortise.VasIndium(Up_ADBeatWish)) + "";
    }
}


/*
 *@param
 *  OldUser     老用户
 *  OpenAsAct   行为触发且初始化
 *  CloseAsAct  行为触发不初始化
 */
public enum AdjustStatus
{
    OldUser,
    OpenAsAct,
    CloseAsAct
}