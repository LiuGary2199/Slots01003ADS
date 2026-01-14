/***
 * 
 * 
 * 网络信息控制
 * 
 * **/
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LitJson;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine.Playables;
using com.adjust.sdk;
//using MoreMountains.NiceVibrations;

public class FixTossThe : MonoBehaviour
{

    public static FixTossThe instance;
    //请求超时时间
    private static float TIMEOUT= 3f;
[UnityEngine.Serialization.FormerlySerializedAs("BaseUrl")]    //base
    public string VaryPen;
[UnityEngine.Serialization.FormerlySerializedAs("BaseLoginUrl")]    //登录url
    public string VaryCharmPen;
[UnityEngine.Serialization.FormerlySerializedAs("BaseConfigUrl")]    //配置url
    public string VaryLegacyPen;
[UnityEngine.Serialization.FormerlySerializedAs("BaseTimeUrl")]    //时间戳url
    public string VaryWishPen;
[UnityEngine.Serialization.FormerlySerializedAs("BaseAdjustUrl")]    //更新AdjustId url
    public string VaryWalingPen;
[UnityEngine.Serialization.FormerlySerializedAs("GameCode")]    //后台gamecode
    public string WishGlen= "20000";
[UnityEngine.Serialization.FormerlySerializedAs("Channel")]
    //channel渠道平台
#if UNITY_IOS
    public string Glacial= "AppStore";
#elif UNITY_ANDROID
    public string Channel = "GooglePlay";
#else
    public string Channel = "Other";
#endif
    //工程包名
    private string ConcedeHoof{ get { return Application.identifier; } }
    //登录url
    private string CharmPen= "";
    //配置url
    private string LegacyPen= "";
    //更新AdjustId url
    private string WalingPen= "";
[UnityEngine.Serialization.FormerlySerializedAs("country")]    //国家
    public string Bravely= "";
[UnityEngine.Serialization.FormerlySerializedAs("ConfigData")]    //服务器Config数据
    public ServerData LegacyCoal;
[UnityEngine.Serialization.FormerlySerializedAs("InitData")]    //游戏内数据
    public Init ClipCoal;
[UnityEngine.Serialization.FormerlySerializedAs("GameData")]    public GameInfo WishCoal;
[UnityEngine.Serialization.FormerlySerializedAs("SlotInfo")]    //Slot数据
    public SlotInfo MythToss;
[UnityEngine.Serialization.FormerlySerializedAs("adManager")]    //ADMortise
    public GameObject NoMortise;
    [HideInInspector]
[UnityEngine.Serialization.FormerlySerializedAs("gaid")]    public string Luce;
    [HideInInspector]
[UnityEngine.Serialization.FormerlySerializedAs("aid")]    public string Hit;
    [HideInInspector]
[UnityEngine.Serialization.FormerlySerializedAs("idfa")]    public string Lean;
    int Major_Crane= 0;
[UnityEngine.Serialization.FormerlySerializedAs("ready")]    public bool Major= false;
[UnityEngine.Serialization.FormerlySerializedAs("BlockRule")]    public BlockRuleData AlphaMean; //屏蔽规则
[UnityEngine.Serialization.FormerlySerializedAs("CashOut_Data")]    public CashOutData BossSow_Coal; //提现相关后台数据
    [HideInInspector] [UnityEngine.Serialization.FormerlySerializedAs("DataFrom")]public string CoalRice; //数据来源 打点用
    //ios 获取idfa函数声明
#if UNITY_IOS
    [DllImport("__Internal")]
    internal extern static void getIDFA();
#endif


    void Awake()
    {
        instance = this;
        CharmPen = VaryCharmPen + WishGlen + "&channel=" + Glacial + "&version=" + Application.version;
        LegacyPen = VaryLegacyPen + WishGlen + "&channel=" + Glacial + "&version=" + Application.version;
        VaryWishPen = VaryLegacyPen + WishGlen + "&channel=" + Glacial + "&version=" + Application.version;
        WalingPen = VaryWalingPen + WishGlen;
    }
    private void Start()
    {
        if (Application.platform == RuntimePlatform.Android)
        {
            AndroidJavaClass aj = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject p = aj.GetStatic<AndroidJavaObject>("currentActivity");
            p.Call("getGaid");
            p.Call("getAid");
        }
        else if (Application.platform == RuntimePlatform.IPhonePlayer)
        {
#if UNITY_IOS
            getIDFA();
            string idfv = UnityEngine.iOS.Device.vendorIdentifier;
            ShipCoalMortise.YewIndium("idfv", idfv);
#endif
        }
        else
        {
            Charm();           //编辑器登录
        }
        //获取config数据
        VasLegacyCoal();

        //提现登录
        CashOutManager.VasCerebral().Login();
    }

    /// <summary>
    /// 获取gaid回调
    /// </summary>
    /// <param name="gaid_str"></param>
    public void gaidAction(string gaid_str)
    {
        Debug.Log("unity收到gaid：" + gaid_str);
        Luce = gaid_str;
        if (Luce == null || Luce == "")
        {
            Luce = ShipCoalMortise.VasIndium("gaid");
        }
        else
        {
            ShipCoalMortise.YewIndium("gaid", Luce);
        }
        Major_Crane++;
        if (Major_Crane == 2)
        {
            Charm();
        }
    }
    /// <summary>
    /// 获取aid回调
    /// </summary>
    /// <param name="aid_str"></param>
    public void aidAction(string aid_str)
    {
        Debug.Log("unity收到aid：" + aid_str);
        Hit = aid_str;
        if (Hit == null || Hit == "")
        {
            Hit = ShipCoalMortise.VasIndium("aid");
        }
        else
        {
            ShipCoalMortise.YewIndium("aid", Hit);
        }
        Major_Crane++;
        if (Major_Crane == 2)
        {
            Charm();
        }
    }
    /// <summary>
    /// 获取idfa成功
    /// </summary>
    /// <param name="message"></param>
    public void idfaSuccess(string message)
    {
        Debug.Log("idfa success:" + message);
        Lean = message;
        ShipCoalMortise.YewIndium("idfa", Lean);
        Charm();
    }
    /// <summary>
    /// 获取idfa失败
    /// </summary>
    /// <param name="message"></param>
    public void idfaFail(string message)
    {
        Debug.Log("idfa fail");
        Lean = ShipCoalMortise.VasIndium("idfa");
        Charm();
    }
    /// <summary>
    /// 登录
    /// </summary>
    public void Charm()
    {
        //获取本地缓存的Local用户ID
        string localId = ShipCoalMortise.VasIndium(CLegacy.Up_DriveBoldIt);

        //没有用户ID，视为新用户，生成用户ID
        if (localId == "" || localId.Length == 0)
        {
            //生成用户随机id
            TimeSpan st = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0);
            string timeStr = Convert.ToInt64(st.TotalSeconds).ToString() + UnityEngine.Random.Range(0, 10).ToString() + UnityEngine.Random.Range(1, 10).ToString() + UnityEngine.Random.Range(1, 10).ToString() + UnityEngine.Random.Range(1, 10).ToString();
            localId = timeStr;
            ShipCoalMortise.YewIndium(CLegacy.Up_DriveBoldIt, localId);
        }

        //拼接登录接口参数
        string url = "";
        if (Application.platform == RuntimePlatform.IPhonePlayer)       //一个参数 - iOS
        {
            url = CharmPen + "&" + "randomKey" + "=" + localId + "&idfa=" + Lean + "&packageName=" + ConcedeHoof;
        }
        else if (Application.platform == RuntimePlatform.Android)  //两个参数 - Android
        {
            url = CharmPen + "&" + "randomKey" + "=" + localId + "&gaid=" + Luce + "&androidId=" + Hit + "&packageName=" + ConcedeHoof;
        }
        else //编辑器
        {
            url = CharmPen + "&" + "randomKey" + "=" + localId + "&packageName=" + ConcedeHoof;
        }

        //获取国家信息
        TaxStratum(() =>
        {
            url += "&country=" + Bravely;
            //登录请求
            FixPoleMortise.VasCerebral().PainVas(url,
                (data) =>
                {
                    Debug.Log("Login 成功" + data.downloadHandler.text);
                    ShipCoalMortise.YewIndium("init_time", DateTime.Now.ToString());
                    ServerUserData serverUserData = JsonMapper.ToObject<ServerUserData>(data.downloadHandler.text);
                    ShipCoalMortise.YewIndium(CLegacy.Up_DriveBesideIt, serverUserData.data.ToString());

                    RapeWalingSeep();
                    if (PlayerPrefs.GetInt("SendedEvent") != 1 && !String.IsNullOrEmpty(SyntaxNail.SortJob))
                        SyntaxNail.RapeSpine();

                },
                () =>
                {
                    Debug.Log("Login 失败");
                });
        });
    }
    /// <summary>
    /// 获取国家
    /// </summary>
    /// <param name="cb"></param>
    private void TaxStratum(Action cb)
    {
        bool callBackReady = false;
        if (String.IsNullOrEmpty(Bravely))
        {
            FixPoleMortise.VasCerebral().PainVas("https://a.mafiagameglobal.com/event/country/", (data) =>
            {
                Bravely = JsonMapper.ToObject<Dictionary<string, string>>(data.downloadHandler.text)["country"];
                Debug.Log("获取国家 成功:" + Bravely);
                if (!callBackReady)
                {
                    callBackReady = true;
                    cb?.Invoke();
                }
            },
            () =>
            {
                Debug.Log("获取国家 失败");
                if (!callBackReady)
                {
                    Bravely = "";
                    callBackReady = true;
                    cb?.Invoke();
                }
            });
        }
        else
        {
            if (!callBackReady)
            {
                callBackReady = true;
                cb?.Invoke();
            }
        }
    }

    /// <summary>
    /// 获取服务器Config数据
    /// </summary>
    private void VasLegacyCoal()
    {
        //获取并存入Config
        FixPoleMortise.VasCerebral().PainVas(LegacyPen,
        (data) =>
        {
            CoalRice = "OnlineData";
            Debug.Log("ConfigData 成功" + data.downloadHandler.text);
            ShipCoalMortise.YewIndium("OnlineData", data.downloadHandler.text);
            YewLegacyCoal(data.downloadHandler.text);
        },
        () =>
        {
            Debug.Log("ConfigData 失败");
            VasSpecificCoal();
        });
    }

    /// <summary>
    /// 获取本地Config数据
    /// </summary>
    private void VasSpecificCoal()
    {
        //是否有缓存
        if (ShipCoalMortise.VasIndium("OnlineData") == "" || ShipCoalMortise.VasIndium("OnlineData").Length == 0)
        {
            Debug.Log("本地数据");
            CoalRice = "LocalData_Updated"; //已联网更新过的数据
            TextAsset json = Resources.Load<TextAsset>("LocationJson/LocationData");
            YewLegacyCoal(json.text);
        }
        else
        {
            Debug.Log("服务器缓存数据");
            CoalRice = "LocalData_Original"; //原始数据
            YewLegacyCoal(ShipCoalMortise.VasIndium("OnlineData"));
        }
    }


    /// <summary>
    /// 解析config数据
    /// </summary>
    /// <param name="configJson"></param>
    void YewLegacyCoal(string configJson)
    {
        //如果已经获得了数据则不再处理
        if (LegacyCoal == null)
        {
            RootData rootData = JsonMapper.ToObject<RootData>(configJson);
            LegacyCoal = rootData.data;
            string gameSeverData = "";
            try
            {
                switch (I2.Loc.LocalizationManager.CurrentLanguage)
                {
                    case "Russian":
                        ClipCoal = JsonMapper.ToObject<Init>(LegacyCoal.init_ru);
                        // gameSeverData = ConfigData.game_date_ru;
                        break;

                    case "Portuguese (Brazil)":
                        ClipCoal = JsonMapper.ToObject<Init>(LegacyCoal.init_br);
                        //  gameSeverData = ConfigData.game_date_br;
                        break;

                    case "Japanese":
                        ClipCoal = JsonMapper.ToObject<Init>(LegacyCoal.init_jp);
                        // gameSeverData = ConfigData.game_date_jp;
                        break;

                    case "Indonesian":
                        //  InitData = JsonMapper.ToObject<Init>(ConfigData.init_id);
                        //  gameSeverData = ConfigData.game_date_id;
                        break;

                    case "English":
                        ClipCoal = JsonMapper.ToObject<Init>(LegacyCoal.init_us);
                        // gameSeverData = ConfigData.game_date_us;
                        break;

                    default:
                        ClipCoal = JsonMapper.ToObject<Init>(LegacyCoal.init);
                        //  gameSeverData = ConfigData.game_data;
                        break;
                }
            }
            catch
            {
                ClipCoal = JsonMapper.ToObject<Init>(LegacyCoal.init);
                //  gameSeverData = ConfigData.game_data;
            }
            WishCoal = JsonMapper.ToObject<GameInfo>(LegacyCoal.gameInfo);
            MythToss = JsonMapper.ToObject<SlotInfo>(LegacyCoal.slotInfo);
            if (!string.IsNullOrEmpty(LegacyCoal.BlockRule))
                AlphaMean = JsonMapper.ToObject<BlockRuleData>(LegacyCoal.BlockRule);
            if (!string.IsNullOrEmpty(LegacyCoal.CashOut_Data))
                BossSow_Coal = JsonMapper.ToObject<CashOutData>(LegacyCoal.CashOut_Data);
            print("当前使用的多语言数据是： " + I2.Loc.LocalizationManager.CurrentLanguage);
            VasBoldToss();
        }
    }
    /// <summary>
    /// 进入游戏
    /// </summary>
    void WishKrill()
    {
        ShipCoalMortise.YewLag("LastSkinID", SyntaxNail.MeBluff() ? 0 : 1);
        //打开admanager
        //NoMortise.SetActive(true);
        //进度条可以继续
        Major = true;
    }

    /// <summary>
    /// 向后台发送adjustId
    /// </summary>
    public void RapeWalingSeep()
    {
        string serverId = ShipCoalMortise.VasIndium(CLegacy.Up_DriveBesideIt);
        string adjustId = WalingClipMortise.Instance.VasWalingSeep();
        if (string.IsNullOrEmpty(serverId) || string.IsNullOrEmpty(adjustId))
        {
            return;
        }

        string url = WalingPen + "&serverId=" + serverId + "&adid=" + adjustId;
        Debug.Log("======    AdjustId   " + adjustId);
        FixPoleMortise.VasCerebral().PainVas(url,
            (data) =>
            {
                Debug.Log("服务器更新adjust adid 成功" + data.downloadHandler.text);
            },
            () =>
            {
                Debug.Log("服务器更新adjust adid 失败");
            });

        CashOutManager.VasCerebral().ReportAdjustID();
    }
[UnityEngine.Serialization.FormerlySerializedAs("UserDataStr")]
    //获取用户信息
    public string BoldCoalWan= "";
[UnityEngine.Serialization.FormerlySerializedAs("UserData")]    public UserInfoData BoldCoal;
    int VasBoldTossBasin= 0;
    void VasBoldToss()
    {
        //还有进入正常模式的可能
        if (PlayerPrefs.HasKey("OtherChance") && PlayerPrefs.GetString("OtherChance") == "YES")
            PlayerPrefs.DeleteKey("Save_AP");
        //已经记录过用户信息 跳过检查
        if (PlayerPrefs.HasKey("OtherChance") && PlayerPrefs.GetString("OtherChance") == "NO")
        {
            WishKrill();
            return;
        }

        //检查归因渠道信息
        //CheckAdjustNetwork();
        //获取用户信息
        string CheckUrl = VaryPen + "/api/client/user/checkUser";
        FixPoleMortise.VasCerebral().PainVas(CheckUrl,
        (data) =>
        {
            BoldCoalWan = data.downloadHandler.text;
            print("+++++ 获取用户数据 成功" + BoldCoalWan);
            UserRootData rootData = JsonMapper.ToObject<UserRootData>(BoldCoalWan);
            BoldCoal = JsonMapper.ToObject<UserInfoData>(rootData.data);
            if (BoldCoalWan.Contains("apple")
            || BoldCoalWan.Contains("Apple")
            || BoldCoalWan.Contains("APPLE"))
                BoldCoal.IsHaveApple = true;
            WishKrill();
        }, () => { });
        Invoke(nameof(ReVasBoldToss), 1);
    }
    void ReVasBoldToss()
    {
        if (!Major)
        {
            VasBoldTossBasin++;
            if (VasBoldTossBasin < 10)
            {
                print("+++++ 获取用户数据失败 重试： " + VasBoldTossBasin);
                VasBoldToss();
            }
            else
            {
                print("+++++ 获取用户数据 失败次数过多，放弃");
                WishKrill();
            }
        }
    }

}
