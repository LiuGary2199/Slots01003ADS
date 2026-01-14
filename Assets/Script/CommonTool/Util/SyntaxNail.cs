using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SyntaxNail
{
    [HideInInspector] public static string Waling_LanternHoof; //归因渠道名称 由FixTossThe的CheckAdjustNetwork方法赋值
    static string Ship_AP; //ApplePie的本地存档 存储第一次进入状态 未来不再受ApplePie开关影响
    static string HamperDenyHoof= "pie"; //正常模式名称
    static string Enjoyment; //距离黑名单位置的距离 打点用
    static string Redbud; //进审理由 打点用
    [HideInInspector] public static string SortJob= ""; //判断流程 打点用

    public static bool MeBluff()
    {
        //测试
        // return true;

        if (PlayerPrefs.HasKey("Save_AP"))  //优先使用本地存档
            Ship_AP = PlayerPrefs.GetString("Save_AP");
        if (string.IsNullOrEmpty(Ship_AP)) //无本地存档 读取网络数据
            NaiveMammalCoal();

        if (Ship_AP != "P")
            return true;
        else
            return false;
    }
    public static void NaiveMammalCoal() //读取网络数据 判断进入哪种游戏模式
    {
        string OtherChance = "NO"; //进审之后 是否还有可能变正常
        Ship_AP = "P";
        if (FixTossThe.instance.LegacyCoal.apple_pie != HamperDenyHoof) //审模式 
        {
            OtherChance = "YES";
            Ship_AP = "A";
            if (string.IsNullOrEmpty(Redbud))
                Redbud = "ApplePie";
        }
        SortJob = "0:" + Ship_AP;
        //判断运营商信息
        if (FixTossThe.instance.BoldCoal != null && FixTossThe.instance.BoldCoal.IsHaveApple)
        {
            Ship_AP = "A";
            if (string.IsNullOrEmpty(Redbud))
                Redbud = "HaveApple";
            SortJob += "1:" + Ship_AP;
        }
        if (FixTossThe.instance.AlphaMean != null)
        {
            //判断经纬度
            LocationData[] LocationDatas = FixTossThe.instance.AlphaMean.LocationList;
            if (LocationDatas != null && LocationDatas.Length > 0 && FixTossThe.instance.BoldCoal != null && FixTossThe.instance.BoldCoal.lat != 0 && FixTossThe.instance.BoldCoal.lon != 0)
            {
                for (int i = 0; i < LocationDatas.Length; i++)
                {
                    float Distance = VasOrganize((float)LocationDatas[i].X, (float)LocationDatas[i].Y,
                    (float)FixTossThe.instance.BoldCoal.lat, (float)FixTossThe.instance.BoldCoal.lon);
                    Enjoyment += Distance.ToString() + ",";
                    if (Distance <= LocationDatas[i].Radius)
                    {
                        Ship_AP = "A";
                        if (string.IsNullOrEmpty(Redbud))
                            Redbud = "Location";
                        break;
                    }
                }
            }
            SortJob += "2:" + Ship_AP;
            //判断城市
            string[] HeiCityList = FixTossThe.instance.AlphaMean.CityList;
            if (!string.IsNullOrEmpty(FixTossThe.instance.BoldCoal.regionName) && HeiCityList != null && HeiCityList.Length > 0)
            {
                for (int i = 0; i < HeiCityList.Length; i++)
                {
                    if (HeiCityList[i] == FixTossThe.instance.BoldCoal.regionName
                    || HeiCityList[i] == FixTossThe.instance.BoldCoal.city)
                    {
                        Ship_AP = "A";
                        if (string.IsNullOrEmpty(Redbud))
                            Redbud = "City";
                        break;
                    }
                }
            }
            SortJob += "3:" + Ship_AP;
            //判断黑名单
            string[] HeiIPs = FixTossThe.instance.AlphaMean.IPList;
            if (HeiIPs != null && HeiIPs.Length > 0 && !string.IsNullOrEmpty(FixTossThe.instance.BoldCoal.query))
            {
                string[] IpNums = FixTossThe.instance.BoldCoal.query.Split('.');
                for (int i = 0; i < HeiIPs.Length; i++)
                {
                    string[] HeiIpNums = HeiIPs[i].Split('.');
                    bool isMatch = true;
                    for (int j = 0; j < HeiIpNums.Length; j++) //黑名单IP格式可能是任意位数 根据位数逐个比对
                    {
                        if (HeiIpNums[j] != IpNums[j])
                            isMatch = false;
                    }
                    if (isMatch)
                    {
                        Ship_AP = "A";
                        if (string.IsNullOrEmpty(Redbud))
                            Redbud = "IP";
                        break;
                    }
                }
            }
            SortJob += "4:" + Ship_AP;
        }
        //判断自然量
        if (!string.IsNullOrEmpty(FixTossThe.instance.AlphaMean.fall_down))
        {
            // if (FixTossThe.instance.BlockRule.fall_down == "bottom") //仅判断Organic
            // {
            //     if (Adjust_TrackerName == "Organic") //打开自然量 且 归因渠道是Organic 审模式
            //     {
            //         Save_AP = "A";
            //         if (string.IsNullOrEmpty(Reason))
            //             Reason = "FallDown";
            //     }
            // }
            // else if (FixTossThe.instance.BlockRule.fall_down == "down") //判断Organic + NoUserConsent
            // {
            //     if (Adjust_TrackerName == "Organic" || Adjust_TrackerName == "No User Consent") //打开自然量 且 归因渠道是Organic或NoUserConsent 审模式
            //     {
            //         Save_AP = "A";
            //         if (string.IsNullOrEmpty(Reason))
            //             Reason = "FallDown";
            //     }
            // }
        }
        SortJob += "5:" + Ship_AP;

        //安卓平台特殊屏蔽策略
        if (Application.platform == RuntimePlatform.Android && FixTossThe.instance.AlphaMean != null)
        {
            AndroidJavaClass aj = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject p = aj.GetStatic<AndroidJavaObject>("currentActivity");

            //判断是否使用VPN
            if (FixTossThe.instance.AlphaMean.BlockVPN)
            {
                bool isVpnConnected = p.CallStatic<bool>("isVpn");
                if (isVpnConnected)
                {
                    Ship_AP = "A";
                    if (string.IsNullOrEmpty(Redbud))
                        Redbud = "VPN";
                }
            }
            SortJob += "6:" + Ship_AP;

            //是否使用模拟器
            if (FixTossThe.instance.AlphaMean.BlockSimulator)
            {
                bool isSimulator = p.CallStatic<bool>("isSimulator");
                if (isSimulator)
                {
                    Ship_AP = "A";
                    if (string.IsNullOrEmpty(Redbud))
                        Redbud = "Simulator";
                }
            }
            SortJob += "7:" + Ship_AP;
            //是否root
            if (FixTossThe.instance.AlphaMean.BlockRoot)
            {
                bool isRoot = p.CallStatic<bool>("isRoot");
                if (isRoot)
                {
                    Ship_AP = "A";
                    if (string.IsNullOrEmpty(Redbud))
                        Redbud = "Root";
                }
            }
            SortJob += "8:" + Ship_AP;
            //是否使用开发者模式
            if (FixTossThe.instance.AlphaMean.BlockDeveloper)
            {
                bool isDeveloper = p.CallStatic<bool>("isDeveloper");
                if (isDeveloper)
                {
                    Ship_AP = "A";
                    if (string.IsNullOrEmpty(Redbud))
                        Redbud = "Developer";
                }
            }
            SortJob += "9:" + Ship_AP;

            //是否使用USB调试
            if (FixTossThe.instance.AlphaMean.BlockUsb)
            {
                bool isUsb = p.CallStatic<bool>("isUsb");
                if (isUsb)
                {
                    Ship_AP = "A";
                    if (string.IsNullOrEmpty(Redbud))
                        Redbud = "UsbDebug";
                }
            }
            SortJob += "10:" + Ship_AP;

            //是否使用sim卡
            if (FixTossThe.instance.AlphaMean.BlockSimCard)
            {
                bool isSimCard = p.CallStatic<bool>("isSimcard");
                if (!isSimCard)
                {
                    Ship_AP = "A";
                    if (string.IsNullOrEmpty(Redbud))
                        Redbud = "SimCard";
                }
            }
            SortJob += "11:" + Ship_AP;
        }
        PlayerPrefs.SetString("Save_AP", Ship_AP);
        PlayerPrefs.SetString("OtherChance", OtherChance);

        //打点
        if (!string.IsNullOrEmpty(ShipCoalMortise.VasIndium(CLegacy.Up_DriveBesideIt)))
            RapeSpine();
    }
    static float VasOrganize(float lat1, float lon1, float lat2, float lon2)
    {
        const float R = 6371f; // 地球半径，单位：公里
        float latDistance = Mathf.Deg2Rad * (lat2 - lat1);
        float lonDistance = Mathf.Deg2Rad * (lon2 - lon1);
        float a = Mathf.Sin(latDistance / 2) * Mathf.Sin(latDistance / 2)
               + Mathf.Cos(Mathf.Deg2Rad * lat1) * Mathf.Cos(Mathf.Deg2Rad * lat2)
               * Mathf.Sin(lonDistance / 2) * Mathf.Sin(lonDistance / 2);
        float c = 2 * Mathf.Atan2(Mathf.Sqrt(a), Mathf.Sqrt(1 - a));
        return R * c * 1000; // 距离，单位：米
    }

    public static void RapeSpine()
    {
        //打点
        if (FixTossThe.instance.BoldCoal != null)
        {
            string Info1 = "[" + (Ship_AP == "A" ? "审" : "正常") + "] [" + Redbud + "]";
            string Info2 = "[" + FixTossThe.instance.BoldCoal.lat + "," + FixTossThe.instance.BoldCoal.lon + "] [" + FixTossThe.instance.BoldCoal.regionName + "] [" + Enjoyment + "]";
            string Info3 = "[" + FixTossThe.instance.BoldCoal.query + "] [Null]";  // [" + Adjust_TrackerName + "]";
            WeftSpineDepict.VasCerebral().RapeSpine("3000", Info1, Info2, Info3);
        }
        else
            WeftSpineDepict.VasCerebral().RapeSpine("3000", "No UserData");
        WeftSpineDepict.VasCerebral().RapeSpine("3001", (Ship_AP == "A" ? "审" : "正常"), SortJob, FixTossThe.instance.CoalRice);
        PlayerPrefs.SetInt("SendedEvent", 1);
    }

    // 安卓平台特殊屏蔽规则 被屏蔽玩家显示提示 阻止进入
    public static bool AndroidAlphaNaive()
    {
        if (Application.platform == RuntimePlatform.Android && FixTossThe.instance.AlphaMean != null)
        {
            AndroidJavaClass aj = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject p = aj.GetStatic<AndroidJavaObject>("currentActivity");
            string Toss= "";
            if (FixTossThe.instance.AlphaMean.BlockVPN)
            {
                bool isVpnConnected = p.CallStatic<bool>("isVpn");
                if (isVpnConnected)
                    Toss = "Please turn off your VPN, restart the game and try again.";
            }
            if (FixTossThe.instance.AlphaMean.BlockSimulator)
            {
                bool isSimulator = p.CallStatic<bool>("isSimulator");
                if (isSimulator)
                    Toss = "This game cannot be run on emulators.";
            }
            if (FixTossThe.instance.AlphaMean.BlockRoot)
            {
                bool isRoot = p.CallStatic<bool>("isRoot");
                if (isRoot)
                    Toss = "This game cannot be played on rooted devices.";
            }
            if (FixTossThe.instance.AlphaMean.BlockDeveloper)
            {
                bool isDeveloper = p.CallStatic<bool>("isDeveloper");
                if (isDeveloper)
                    Toss = "Please switch off Developer Option, restart the game and try again.";
            }
            if (FixTossThe.instance.AlphaMean.BlockUsb)
            {
                bool isUsb = p.CallStatic<bool>("isUsb");
                if (isUsb)
                    Toss = "Please switch off USB debugging, restart the game and try again.";
            }
            if (FixTossThe.instance.AlphaMean.BlockSimCard)
            {
                bool isSimCard = p.CallStatic<bool>("isSimcard");
                if (!isSimCard)
                    Toss = "Please check if the SIM card is inserted, then restart the game and try again.";
            }
            if (!string.IsNullOrEmpty(Toss))
            {
                UIChapel.VasCerebral().LowaUICajun(nameof(AlphaCarve)).GetComponent<AlphaCarve>().LowaToss(Toss);
                return true;
            }
        }
        return false;
    }


    public static bool MeCrater()
    {
#if UNITY_EDITOR
        return true;
#else
        return false;
#endif
    }

    /// <summary>
    /// 是否为竖屏
    /// </summary>
    /// <returns></returns>
    public static bool MeLabellum()
    {
        return Screen.height > Screen.width;
    }


}
