using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using com.adjust.sdk;
using LitJson;

public class ADMortise : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("MAX_SDK_KEY")]    public string MAX_SDK_KEY= "";
[UnityEngine.Serialization.FormerlySerializedAs("MAX_REWARD_ID")]    public string MAX_REWARD_ID= "";
[UnityEngine.Serialization.FormerlySerializedAs("MAX_INTER_ID")]    public string MAX_INTER_ID= "";
[UnityEngine.Serialization.FormerlySerializedAs("isTest")]
    public bool UpRole= false;
    public static ADMortise Cerebral{ get; private set; }

    private int GramaTrilogy;   // 广告加载失败后，重新加载广告次数
    private bool UpPertainGo;     // 是否正在播放广告，用于判断切换前后台时是否增加计数

    public int DrumWorkWishCounter{ get; private set; }   // 距离上次广告的时间间隔
    public int America101{ get; private set; }     // 定时插屏(101)计数器
    public int America102{ get; private set; }     // NoThanks插屏(102)计数器
    public int America103{ get; private set; }     // 后台回前台插屏(103)计数器

    private string FathomCrustalHoof;
    private Action<bool> FathomPaneBuzzHiccup;    // 激励视频回调
    private bool FathomBeneath;     // 激励视频是否成功收到奖励
    private string FathomReign;     // 激励视频的打点

    private string BiographicalCrustalHoof;
    private int BiographicalCold;      // 当前播放的插屏类型，101/102/103
    private string BiographicalReign;     // 插屏广告的的打点
    public bool SteamWishIrritability{ get; private set; } // 定时插屏暂停播放

    private List<Action<ADType>> NoTressedSnowstorm;    // 广告播放完成回调列表，用于其他系统广告计数（例如商店看广告任务）

    private long DistinctiveRoughAlongside;     // 切后台时的时间戳
    private Ad_CustomData TemperGoHaliteCoal; //激励视频自定义数据
    private Ad_CustomData IrritabilityGoHaliteCoal; //插屏自定义数据

    private void Awake()
    {
        Cerebral = this;
    }

    private void OnEnable()
    {
        SteamWishIrritability = false;
        UpPertainGo = false;
        DrumWorkWishCounter = 999;  // 初始时设置一个较大的值，不阻塞插屏广告
        FathomBeneath = false;

        // Android平台将Adjust的adid传给Max；iOS将randomKey传给Max
#if UNITY_ANDROID
        MaxSdk.SetSdkKey(VasSystemCoal.DecryptDES(MAX_SDK_KEY));
        // 将adjust id 传给Max
        string adjustId = ShipCoalMortise.GetString(CLegacy.sv_AdjustAdid);
        if (string.IsNullOrEmpty(adjustId))
        {
            adjustId = Adjust.getAdid();
        }
        if (!string.IsNullOrEmpty(adjustId))
        {
            MaxSdk.SetUserId(adjustId);
            MaxSdk.InitializeSdk();
            ShipCoalMortise.SetString(CLegacy.sv_AdjustAdid, adjustId);
        }
        else
        {
            StartCoroutine(setAdjustAdid());
        }
#else
        MaxSdk.SetSdkKey(VasSystemCoal.CrippleDES(MAX_SDK_KEY));
        MaxSdk.SetUserId(ShipCoalMortise.VasIndium(CLegacy.Up_DriveBoldIt));
        MaxSdk.InitializeSdk();
#endif

        MaxSdkCallbacks.OnSdkInitializedEvent += (MaxSdkBase.SdkConfiguration sdkConfiguration) =>
        {
            // 打开调试模式
            //MaxSdk.ShowMediationDebugger();

            IncubationIndicateAds();
            MaxSdk.SetCreativeDebuggerEnabled(true);

            // 每秒执行一次计数
            InvokeRepeating(nameof(BluishBabble), 1, 1);
        };
    }

    IEnumerator SayWalingSeep()
    {
        int i = 0;
        while (i < 5)
        {
            yield return new WaitForSeconds(1);
            if (SyntaxNail.MeCrater())
            {
                MaxSdk.SetUserId(ShipCoalMortise.VasIndium(CLegacy.Up_DriveBoldIt));
                MaxSdk.InitializeSdk();
                yield break;
            }
            else
            {
                string adjustId = Adjust.getAdid();
                if (!string.IsNullOrEmpty(adjustId))
                {
                    MaxSdk.SetUserId(adjustId);
                    MaxSdk.InitializeSdk();
                    ShipCoalMortise.YewIndium(CLegacy.Up_WalingSeep, adjustId);
                    yield break;
                }
            }
            i++;
        }
        if (i == 5)
        {
            MaxSdk.SetUserId(ShipCoalMortise.VasIndium(CLegacy.Up_DriveBoldIt));
            MaxSdk.InitializeSdk();
        }
    }

    public void IncubationIndicateAds()
    {
        // Attach callback
        MaxSdkCallbacks.Rewarded.OnAdLoadedEvent += OnRewardedAdLoadedEvent;
        MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent += OnRewardedAdLoadFailedEvent;
        MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += OnRewardedAdDisplayedEvent;
        MaxSdkCallbacks.Rewarded.OnAdClickedEvent += OnRewardedAdClickedEvent;
        MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += OnRewardedAdRevenuePaidEvent;
        MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += OnRewardedAdHiddenEvent;
        MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += OnRewardedAdFailedToDisplayEvent;
        MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += OnRewardedAdReceivedRewardEvent;

        MaxSdkCallbacks.Interstitial.OnAdLoadedEvent += OnInterstitialLoadedEvent;
        MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent += OnInterstitialLoadFailedEvent;
        MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent += OnInterstitialDisplayedEvent;
        MaxSdkCallbacks.Interstitial.OnAdClickedEvent += OnInterstitialClickedEvent;
        MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent += OnInterstitialRevenuePaidEvent;
        MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += OnInterstitialHiddenEvent;
        MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += OnInterstitialAdFailedToDisplayEvent;

        // Load the first rewarded ad
        LarkIndicateGo();

        // Load the first interstitial
        LarkIrritability();
    }

    private void LarkIndicateGo()
    {
        MaxSdk.LoadRewardedAd(MAX_REWARD_ID);
    }

    private void LarkIrritability()
    {
        MaxSdk.LoadInterstitial(MAX_INTER_ID);
    }

    private void OnRewardedAdLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Rewarded ad is ready for you to show. MaxSdk.IsRewardedAdReady(adUnitId) now returns 'true'.

        // Reset retry attempt
        GramaTrilogy = 0;
        FathomCrustalHoof = adInfo.NetworkName;

        TemperGoHaliteCoal = new Ad_CustomData();
        TemperGoHaliteCoal.user_id = CashOutManager.VasCerebral().Data.UserID;
        TemperGoHaliteCoal.version = Application.version;
        TemperGoHaliteCoal.request_id = CashOutManager.VasCerebral().EcpmRequestID();
        TemperGoHaliteCoal.vendor = adInfo.NetworkName;
    }

    private void OnRewardedAdLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
    {
        // Rewarded ad failed to load 
        // AppLovin recommends that you retry with exponentially higher delays, up to a maximum delay (in this case 64 seconds).

        GramaTrilogy++;
        double retryDelay = Math.Pow(2, Math.Min(6, GramaTrilogy));

        Invoke(nameof(LarkIndicateGo), (float)retryDelay);
    }

    private void OnRewardedAdDisplayedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
#if UNITY_IOS
        RaiseThe.VasCerebral().OxRaiseDecide = !RaiseThe.VasCerebral().OxRaiseDecide;
        Time.timeScale = 0;
#endif
    }

    private void OnRewardedAdFailedToDisplayEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
    {
        // Rewarded ad failed to display. AppLovin recommends that you load the next ad.
        LarkIndicateGo();
        UpPertainGo = false;
    }

    private void OnRewardedAdClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {

    }

    private void OnRewardedAdHiddenEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Rewarded ad is hidden. Pre-load the next ad
#if UNITY_IOS
        Time.timeScale = 1;
        RaiseThe.VasCerebral().OxRaiseDecide = !RaiseThe.VasCerebral().OxRaiseDecide;
#endif

        UpPertainGo = false;
        LarkIndicateGo();
        if (FathomBeneath)
        {
            FathomBeneath = false;
            FathomPaneBuzzHiccup?.Invoke(true);

            SweetGoWorkBeneath(ADType.Rewarded);
            WeftSpineDepict.VasCerebral().RapeSpine("9007", FathomReign);
        }
        else
        {
            FathomPaneBuzzHiccup?.Invoke(false);
        }

        // 上报ecpm
        CashOutManager.VasCerebral().ReportEcpm(adInfo, TemperGoHaliteCoal.request_id, "REWARD");
        
        AdSceneManager.Instance.PlaySDK();
        
    }

    private void OnRewardedAdReceivedRewardEvent(string adUnitId, MaxSdk.Reward reward, MaxSdkBase.AdInfo adInfo)
    {
        // The rewarded ad displayed and the user should receive the reward.
        FathomBeneath = true;
    }

    private void OnRewardedAdRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo info)
    {
        // Ad revenue paid. Use this callback to track user revenue.
        //从MAX获取收入数据
        var adRevenue = new AdjustAdRevenue(AdjustConfig.AdjustAdRevenueSourceAppLovinMAX);
        adRevenue.setRevenue(info.Revenue, "USD");
        adRevenue.setAdRevenueNetwork(info.NetworkName);
        adRevenue.setAdRevenueUnit(info.AdUnitIdentifier);
        adRevenue.setAdRevenuePlacement(info.Placement);

        //发回收入数据给自己后台
        string countryCodeByMAX = MaxSdk.GetSdkConfiguration().CountryCode; // "US" for the United States, etc - Note: Do not confuse this with currency code which is "USD"
        WeftSpineDepict.VasCerebral().RapeSpine("9008", info.Revenue.ToString(), countryCodeByMAX);

        //带广告收入的漏传策略
        //WalingClipMortise.Instance.AddAdCount(countryCodeByMAX, info.Revenue);

        string adjustAdid = WalingClipMortise.Instance.VasWalingSeep();
        //发回收入数据给Adjust
        if (!string.IsNullOrEmpty(adjustAdid))
        {
            Adjust.trackAdRevenue(adRevenue);
            UnityEngine.Debug.Log("Max to Adjust (rewarded), adUnitId:" + adUnitId + ", revenue:" + info.Revenue + ", network:" + info.NetworkName + ", unit:" + info.AdUnitIdentifier + ", placement:" + info.Placement);
        }

        // 发回收入数据给Mintegral
        if (!string.IsNullOrEmpty(adjustAdid))
        {
#if UNITY_ANDROID || UNITY_IOS
            MBridgeRevenueParamsEntity mBridgeRevenueParamsEntity = new MBridgeRevenueParamsEntity(MBridgeRevenueParamsEntity.ATTRIBUTION_PLATFORM_ADJUST, adjustAdid);
            ///MaxSdkBase.AdInfo类型的adInfo
            mBridgeRevenueParamsEntity.SetMaxAdInfo(info);
            MBridgeRevenueManager.Track(mBridgeRevenueParamsEntity);
            UnityEngine.Debug.Log(nameof(MBridgeRevenueManager) + "~Rewarded revenue:" + info.Revenue);
#endif
        }
    }

    private void OnInterstitialLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Interstitial ad is ready for you to show. MaxSdk.IsInterstitialReady(adUnitId) now returns 'true'

        // Reset retry attempt
        GramaTrilogy = 0;
        BiographicalCrustalHoof = adInfo.NetworkName;

        IrritabilityGoHaliteCoal = new Ad_CustomData();
        IrritabilityGoHaliteCoal.user_id = CashOutManager.VasCerebral().Data.UserID;
        IrritabilityGoHaliteCoal.version = Application.version;
        IrritabilityGoHaliteCoal.request_id = CashOutManager.VasCerebral().EcpmRequestID();
        IrritabilityGoHaliteCoal.vendor = adInfo.NetworkName;
    }

    private void OnInterstitialLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
    {
        // Interstitial ad failed to load 
        // AppLovin recommends that you retry with exponentially higher delays, up to a maximum delay (in this case 64 seconds)

        GramaTrilogy++;
        double retryDelay = Math.Pow(2, Math.Min(6, GramaTrilogy));

        Invoke(nameof(LarkIrritability), (float)retryDelay);
    }

    private void OnInterstitialDisplayedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
#if UNITY_IOS
        RaiseThe.VasCerebral().OxRaiseDecide = !RaiseThe.VasCerebral().OxRaiseDecide;
        Time.timeScale = 0;
#endif
    }

    private void OnInterstitialAdFailedToDisplayEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
    {
        // Interstitial ad failed to display. AppLovin recommends that you load the next ad.
        LarkIrritability();
        UpPertainGo = false;
    }

    private void OnInterstitialClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo) { }

    private void OnInterstitialRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo info)
    {
        //从MAX获取收入数据
        var adRevenue = new AdjustAdRevenue(AdjustConfig.AdjustAdRevenueSourceAppLovinMAX);
        adRevenue.setRevenue(info.Revenue, "USD");
        adRevenue.setAdRevenueNetwork(info.NetworkName);
        adRevenue.setAdRevenueUnit(info.AdUnitIdentifier);
        adRevenue.setAdRevenuePlacement(info.Placement);

        //发回收入数据给自己后台
        string countryCodeByMAX = MaxSdk.GetSdkConfiguration().CountryCode; // "US" for the United States, etc - Note: Do not confuse this with currency code which is "USD"
        WeftSpineDepict.VasCerebral().RapeSpine("9108", info.Revenue.ToString(), countryCodeByMAX);

        //带广告收入的漏传策略
        //WalingClipMortise.Instance.AddAdCount(countryCodeByMAX, info.Revenue);

        //发回收入数据给Adjust
        if (!string.IsNullOrEmpty(WalingClipMortise.Instance.VasWalingSeep()))
        {
            Adjust.trackAdRevenue(adRevenue);
            UnityEngine.Debug.Log("Max to Adjust (interstitial), adUnitId:" + adUnitId + ", revenue:" + info.Revenue + ", network:" + info.NetworkName + ", unit:" + info.AdUnitIdentifier + ", placement:" + info.Placement);
        }

        // 发回收入数据给Mintegral
        string adjustAdid = WalingClipMortise.Instance.VasWalingSeep();
        if (!string.IsNullOrEmpty(adjustAdid))
        {
#if UNITY_ANDROID || UNITY_IOS
            MBridgeRevenueParamsEntity mBridgeRevenueParamsEntity = new MBridgeRevenueParamsEntity(MBridgeRevenueParamsEntity.ATTRIBUTION_PLATFORM_ADJUST, adjustAdid);
            ///MaxSdkBase.AdInfo类型的adInfo
            mBridgeRevenueParamsEntity.SetMaxAdInfo(info);
            MBridgeRevenueManager.Track(mBridgeRevenueParamsEntity);
            UnityEngine.Debug.Log(nameof(MBridgeRevenueManager) + "~Interstitial revenue:" + info.Revenue);
#endif
        }
    }

    private void OnInterstitialHiddenEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Interstitial ad is hidden. Pre-load the next ad.
#if UNITY_IOS
        Time.timeScale = 1;
        RaiseThe.VasCerebral().OxRaiseDecide = !RaiseThe.VasCerebral().OxRaiseDecide;
#endif
        LarkIrritability();

        SweetGoWorkBeneath(ADType.Interstitial);
        WeftSpineDepict.VasCerebral().RapeSpine("9107", BiographicalReign);
        // 上报ecpm
        CashOutManager.VasCerebral().ReportEcpm(adInfo, IrritabilityGoHaliteCoal.request_id, "INTER");
        
        AdSceneManager.Instance.PlaySDK();
        
    }


    /// <summary>
    /// 播放激励视频广告
    /// </summary>
    /// <param name="callBack"></param>
    /// <param name="index"></param>
    public void MuteTemperErect(Action<bool> callBack, string index)
    {
        if (UpRole)
        {
            callBack(true);
            SweetGoWorkBeneath(ADType.Rewarded);
            return;
        }

        bool rewardVideoReady = MaxSdk.IsRewardedAdReady(MAX_REWARD_ID);
        FathomPaneBuzzHiccup = callBack;
        if (rewardVideoReady)
        {
            // 打点
            FathomReign = index;
            WeftSpineDepict.VasCerebral().RapeSpine("9002", index);
            UpPertainGo = true;
            FathomBeneath = false;
            string placement = index + "_" + FathomCrustalHoof;
            TemperGoHaliteCoal.placement_id = placement;
            MaxSdk.ShowRewardedAd(MAX_REWARD_ID, placement, JsonMapper.ToJson(TemperGoHaliteCoal));
            AdSceneManager.Instance.StopSDK();
        }
        else
        {
            IndexMortise.VasCerebral().LowaIndex("No ads right now, please try it later.");
            FathomPaneBuzzHiccup(false);
        }
        
     
        
    }

    /// <summary>
    /// 播放插屏广告
    /// </summary>
    /// <param name="index"></param>
    public void MuteIrritabilityGo(int index)
    {
        if (index == 101 || index == 102 || index == 103)
        {
            UnityEngine.Debug.LogError("广告点位不允许为101、102、103");
            return;
        }

        MuteIrritability(index);
    }

    /// <summary>
    /// 播放插屏广告
    /// </summary>
    /// <param name="index">101/102/103</param>
    /// <param name="customIndex">用户自定义点位</param>
    private void MuteIrritability(int index, int customIndex = 0)
    {
        BiographicalCold = index;

        if (UpPertainGo)
        {
            return;
        }

        //这个参数很少有游戏会用 需要的时候自己再打开
        // 当用户过关数 < trial_MaxNum时，不弹插屏广告
        int sv_trialNum = ShipCoalMortise.VasLag(CLegacy.Up_No_Pupil_Fix);
        int trial_MaxNum = int.Parse(FixTossThe.instance.LegacyCoal.trial_MaxNum);
        if (sv_trialNum < trial_MaxNum)
        {
            return;
        }

        // 时间间隔低于阈值，不播放广告
        if (DrumWorkWishCounter < int.Parse(FixTossThe.instance.LegacyCoal.inter_freq))
        {
            return;
        }

        if (UpRole)
        {
            SweetGoWorkBeneath(ADType.Interstitial);
            return;
        }

        bool interstitialVideoReady = MaxSdk.IsInterstitialReady(MAX_INTER_ID);
        if (interstitialVideoReady)
        {
            UpPertainGo = true;
            // 打点
            string point = index.ToString();
            if (customIndex > 0)
            {
                point += customIndex.ToString().PadLeft(2, '0');
            }
            BiographicalReign = point;
            WeftSpineDepict.VasCerebral().RapeSpine("9102", point);
            string placement = point + "_" + BiographicalCrustalHoof;
            IrritabilityGoHaliteCoal.placement_id = placement;
            MaxSdk.ShowInterstitial(MAX_INTER_ID, placement, JsonMapper.ToJson(IrritabilityGoHaliteCoal));
            AdSceneManager.Instance.StopSDK();
        }
        
   
    }

    /// <summary>
    /// 每秒更新一次计数器 - 101计数器 和 时间间隔计数器
    /// </summary>
    private void BluishBabble()
    {
        DrumWorkWishCounter++;

        int relax_interval = int.Parse(FixTossThe.instance.LegacyCoal.relax_interval);
        // 计时器阈值设置为0或负数时，关闭广告101；
        // 播放广告期间不计数；
        if (relax_interval <= 0 || UpPertainGo)
        {
            return;
        }
        else
        {
            America101++;
            if (America101 >= relax_interval && !SteamWishIrritability)
            {
                MuteIrritability(101);
            }
        }
    }

    /// <summary>
    /// NoThanks插屏 - 102
    /// </summary>
    public void ItHeraldRotBasin(int customIndex = 0)
    {
        // 用户行为累计次数计数器阈值设置为0或负数时，关闭广告102
        int nextlevel_interval = int.Parse(FixTossThe.instance.LegacyCoal.nextlevel_interval);
        if (nextlevel_interval <= 0)
        {
            return;
        }
        else
        {
            America102 = ShipCoalMortise.VasLag("NoThanksCount") + 1;
            ShipCoalMortise.YewLag("NoThanksCount", America102);
            if (America102 >= nextlevel_interval)
            {
                MuteIrritability(102, customIndex);
            }
        }
    }

    /// <summary>
    /// 前后台切换计数器 - 103
    /// </summary>
    /// <param name="pause"></param>
    private void OnApplicationPause(bool pause)
    {
        if (!pause)
        {
            // 切回前台
            if (!UpPertainGo)
            {
                // 前后台切换时，播放间隔计数器需要累加切到后台的时间
                if (DistinctiveRoughAlongside > 0)
                {
                    DrumWorkWishCounter += (int)(GainNail.Calcium() - DistinctiveRoughAlongside);
                    DistinctiveRoughAlongside = 0;
                }
                // 后台切回前台累计次数，后台配置为0或负数，关闭该广告
                int inter_b2f_count = int.Parse(FixTossThe.instance.LegacyCoal.inter_b2f_count);
                if (inter_b2f_count <= 0)
                {
                    return;
                }
                else
                {
                    America103++;
                    if (America103 >= inter_b2f_count)
                    {
                        MuteIrritability(103);
                    }
                }
            }
        }
        else
        {
            // 切到后台
            DistinctiveRoughAlongside = GainNail.Calcium();
        }
    }

    /// <summary>
    /// 暂停定时插屏播放 - 101
    /// </summary>
    public void RoughWishIrritability()
    {
        SteamWishIrritability = true;
    }

    /// <summary>
    /// 恢复定时插屏播放 - 101
    /// </summary>
    public void BreachWishIrritability()
    {
        SteamWishIrritability = false;
    }

    /// <summary>
    /// 更新游戏的TrialNum
    /// </summary>
    /// <param name="num"></param>
    public void UnlikeMeterNum(int num)
    {
        ShipCoalMortise.YewLag(CLegacy.Up_No_Pupil_Fix, num);
    }

    /// <summary>
    /// 注册看广告的回调事件
    /// </summary>
    /// <param name="callback"></param>
    public void NecklaceWorkEgyptian(Action<ADType> callback)
    {
        if (NoTressedSnowstorm == null)
        {
            NoTressedSnowstorm = new List<Action<ADType>>();
        }

        if (!NoTressedSnowstorm.Contains(callback))
        {
            NoTressedSnowstorm.Add(callback);
        }
    }

    /// <summary>
    /// 广告播放成功后，执行看广告回调事件
    /// </summary>
    private void SweetGoWorkBeneath(ADType adType)
    {
        UpPertainGo = false;
        // 播放间隔计数器清零
        DrumWorkWishCounter = 0;
        // 插屏计数器清零
        if (adType == ADType.Interstitial)
        {
            // 计数器清零
            if (BiographicalCold == 101)
            {
                America101 = 0;
            }
            else if (BiographicalCold == 102)
            {
                America102 = 0;
                ShipCoalMortise.YewLag("NoThanksCount", 0);
            }
            else if (BiographicalCold == 103)
            {
                America103 = 0;
            }
        }

        // 看广告总数+1
        ShipCoalMortise.YewLag(CLegacy.Up_Italy_No_Fix + adType.ToString(), ShipCoalMortise.VasLag(CLegacy.Up_Italy_No_Fix + adType.ToString()) + 1);
        // 真提现任务 
        if (adType == ADType.Rewarded)
            CashOutManager.VasCerebral().AddTaskValue("Ad", 1);

        // 回调
        if (NoTressedSnowstorm != null && NoTressedSnowstorm.Count > 0)
        {
            foreach (Action<ADType> callback in NoTressedSnowstorm)
            {
                callback?.Invoke(adType);
            }
        }
    }

    /// <summary>
    /// 获取总的看广告次数
    /// </summary>
    /// <returns></returns>
    public int VasBrantGoOdd(ADType adType)
    {
        return ShipCoalMortise.VasLag(CLegacy.Up_Italy_No_Fix + adType.ToString());
    }
}

public enum ADType { Interstitial, Rewarded }

[System.Serializable]
public class Ad_CustomData //广告自定义数据
{
    public string user_id; //用户id
    public string version; //版本号
    public string request_id; //请求id
    public string vendor; //渠道
    public string placement_id; //广告位id
}