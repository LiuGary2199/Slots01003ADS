/**
 * 
 * 常量配置
 * 
 * 
 * **/
using System.CodeDom;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CLegacy
{
    #region 常量字段
    //登录url
    public const string CharmPen= "/api/client/user/getId?gameCode=";
    //配置url
    public const string LegacyPen= "/api/client/config?gameCode=";
    //时间戳url
    public const string WishPen= "/api/client/common/current_timestamp?gameCode=";
    //更新AdjustId url
    public const string WalingPen= "/api/client/user/setAdjustId?gameCode=";
    #endregion

    #region 本地存储的字符串
    /// <summary>
    /// 本地用户id (string)
    /// </summary>
    public const string Up_DriveBoldIt= "sv_LocalUserId";
    /// <summary>
    /// 本地服务器id (string)
    /// </summary>
    public const string Up_DriveBesideIt= "sv_LocalServerId";
    /// <summary>
    /// 是否是新用户玩家 (bool)
    /// </summary>
    public const string Up_MeHerRancho= "sv_IsNewPlayer";

    //用户当前登录时间
    public const string Up_BoldCharmSod= "sv_UserLoginDay";
    /// <summary>
    /// 签到次数 (int)
    /// </summary>
    public const string Up_BatheFoundVasBasin= "sv_DailyBounsGetCount";
    /// <summary>
    /// 签到最后日期 (int)
    /// </summary>
    public const string Up_BatheFoundGain= "sv_DailyBounsDate";
    /// <summary>
    /// 新手引导完成的步数
    /// </summary>
    public const string Up_HerBoldStep= "sv_NewUserStep";
    /// <summary>
    /// 金币余额
    /// </summary>
    public const string Up_WhigCoin= "sv_GoldCoin";
    /// <summary>
    /// 累计金币总数
    /// </summary>
    public const string Up_SubjectiveWhigCold= "sv_CumulativeGoldCoin";
    /// <summary>
    /// 钻石/现金余额
    /// </summary>
    public const string Up_Avant= "sv_Token";
    /// <summary>
    /// 累计钻石/现金总数
    /// </summary>
    public const string Up_SubjectiveAvant= "sv_CumulativeToken";
    /// <summary>
    /// 钻石Amazon
    /// </summary>
    public const string Up_France= "sv_Amazon";
    /// <summary>
    /// 累计Amazon总数
    /// </summary>
    public const string Up_SubjectiveFrance= "sv_CumulativeAmazon";
    /// <summary>
    /// 游戏总时长
    /// </summary>
    public const string Up_BrantWishWish= "sv_TotalGameTime";
    /// <summary>
    /// 第一次获得钻石奖励
    /// </summary>
    public const string Up_DozenVasAvant= "sv_FirstGetToken";
    /// <summary>
    /// 是否已显示评级弹框
    /// </summary>
    public const string Up_DigLowaAbleCarve= "sv_HasShowRatePanel";
    /// <summary>
    /// 累计Roblox奖券总数
    /// </summary>
    public const string Up_SubjectiveSpidery= "sv_CumulativeLottery";
    /// <summary>
    /// 已经通过一次的关卡(int array)
    /// </summary>
    public const string Up_ImproveHangIcicle= "sv_AlreadyPassLevels";
    /// <summary>
    /// 新手引导
    /// </summary>
    public const string Up_HerBoldSortCandid= "sv_NewUserStepFinish";
    public const string Up_Wavy_Ocean_Crane= "sv_task_level_count";
    // 是否第一次使用过slot
    public const string Up_DozenMyth= "sv_FirstSlot";
    /// <summary>
    /// adjust adid
    /// </summary>
    public const string Up_WalingSeep= "sv_AdjustAdid";

    /// <summary>
    /// 广告相关 - trial_num
    /// </summary>
    public const string Up_No_Pupil_Fix= "sv_ad_trial_num";
    /// <summary>
    /// 看广告总次数
    /// </summary>
    public const string Up_Italy_No_Fix= "sv_total_ad_num";
    
    //Soin点击次数
    public const string Up_WindBasin= "sv_SpinCount";
    //Spin总点击次数
    public const string Up_AllWindBasin= "sv_AllSpinCount";
    //spin每日点击次数
    public const string Up_BatheWindBasin= "sv_DailySpinCount";
    //每日补偿点击次数
    public const string Up_BatheUnderwaterBasin= "sv_DailyCompensateCount";
    
    //FreeSpin状态
    public const string Up_LampWindFinal= "sv_FreeSpinStage";
    //FreeSpin进度
    //public const string sv_FreeSpinSchedule = "sv_FreeSpinSchedule";
    //FreeSpin剩余次数
    public const string Up_LampWindBasin= "sv_FreeSpinCount";
    //FreeSpin本次积攒的金币数
    public const string Up_LampWindCold= "sv_FreeSpinCoin";
    //FreeSpin本次积攒的现金数
    public const string Up_LampWindBoss= "sv_FreeSpinCash";
    //FreeSpin本次现金中奖次数
    public const string Up_LampWindVasBossBasin= "sv_FreeSpinGetCashCount";
    
    //倒计时回复时间
    public const string Up_WindTaxonomyWish= "sv_SpinRecomingTime";
    //这次获取的现金
    public const string Up_SageBossBasin= "sv_OnceCashCount";
    //这次获取的金币
    public const string Up_SageColdBasin= "sv_OnceCoinCount";
    //spin按钮的状态
    public const string Up_WindCrook= "sv_SpinState";
    
    //777特有逻辑star存储数据
    public const string Up_HintSilly= "sv_starThree";
    public const string Up_HintCure= "sv_starFour";
    public const string Up_HintLet= "sv_starTen";
    //是否点击过Spin
    public const string Up_MeAlarmWind= "sv_IsClickSpin";
    //每日现金翻倍次数
    public const string Up_BatheInjuryBossBasin= "sv_DailyDoubleCashCount";
    //换天
    public const string Up_SodVerbal= "sv_DayRecord";
    //Key数量
    public const string Up_ToeBasin= "sv_KeyCount";
    //key获得奖励页面奖励数量
    public const string Up_TemperToeBasin= "sv_RewardKeyCount";
    //钥匙页面看广告获得奖励次数啊
    public const string Up_GhostToeADBasin= "sv_WatchKeyADCount";
    //Ring数量
    public const string Up_FlueBasin= "sv_RingCount";
    //bottle数量
    public const string Up_WorthyBasin= "sv_BottleCount";
    //箱子奖励累心
    public const string Up_GooseCold= "sv_ChestType";
    //当前开箱数量
    public const string Up_GooseCalciumBasin= "sv_ChestCurrentCount";
    //当前开的箱子
    public const string Up_GooseCReign= "sv_ChestCIndex";
    //不同的奖励类型
    public const string Up_DecideTemper= "sv_SwitchReward";
    //转轮奖励数值
    public const string Up_LaborTemper= "sv_WheelReward";
    //当天金币开启金猪次数
    public const string Up_BatheAsiaDyColdBasin= "sv_DailyOpenByCoinCount";
    //金猪进度
    public const string Up_ColdLawOil= "sv_CoinPigSch";
    //金猪等级
    public const string Up_ColdLawArgue= "sv_CoinPigLevel";
    //开启金猪点击次数
    public const string Up_AsiaColdLawDyAlarm= "sv_OpenCoinPigByClick";
    #endregion

    #region 监听发送的消息

    /// <summary>
    /// 有窗口打开
    /// </summary>
    public static string mg_RecessAsia= "mg_WindowOpen";
    /// <summary>
    /// 窗口关闭
    /// </summary>
    public static string ID_RecessAdept= "mg_WindowClose";
    /// <summary>
    /// 关卡结算时传值
    /// </summary>
    public static string ID_Or_Juxtaposition= "mg_ui_levelcomplete";
    /// <summary>
    /// 增加金币
    /// </summary>
    public static string ID_Or_Discuss= "mg_ui_addgold";
    /// <summary>
    /// 增加钻石/现金
    /// </summary>
    public static string ID_Or_Ordnance= "mg_ui_addtoken";
    /// <summary>
    /// 增加amazon
    /// </summary>
    public static string ID_Or_Modernize= "mg_ui_addamazon";

    /// <summary>
    /// 游戏暂停/继续
    /// </summary>
    public static string ID_WishSpeaker= "mg_GameSuspend";
    
    //老虎机剩余点击次数
    public static string ID_WindBasin= "mg_SpinCount";
    
    //开启FreeSpin
    public static string ID_LampWindScour= "mg_FreeSpinStart";

    //关闭FreeSpin
    public static string ID_LampWindTrim= "mg_FreeSpinStop";

    //FreeSpin值发生变化
    public static string ID_LampWindScoutLatter= "mg_FreeSpinValueChange";

    //显示页面
    public static string ID_LowaCarve= "mg_ShowPanel";
    //spin按钮状态改变
    public static string ID_WindJarCrook= "mg_SpinBtnState";
    //滚动停止
    public static string ID_MythTrim= "mg_SlotStop";
    
    //停止播放老虎机连线动画
    public static string ID_TrimMythBlue= "mg_StopSlotLine";
    //开始播放老虎机连线动画
    public static string ID_ScourMythBlue= "mg_StartSlotLine";
    //展示动画
    public static string ID_LowaSandstone= "mg_ShowAnimation";
    
    //恢复Spin状态
    public static string ID_AbsorbWindJarAlarm= "mg_RecoveSpinBtnClick";
    
    //Spin Scroll滚动完成
    public static string ID_MythDigest_Gradient= "mg_SlotScroll_Complete";
    //棋子特效动画
    public static string ID_HammerSandstone= "mg_EffectAnimation";
    //棋子特效动画完成后续
    public static string ID_OakHammerSandstone= "mg_EndEffectAnimation";
    //获取钥匙奖励页面
    public static string ID_VasToeTemper= "mg_GetKeyReward";
    //获取bottle奖励页面
    public static string ID_VasWorthyTemper= "mg_GetBottleReward";
    //控制金猪动画
    public static string ID_RelieveColdLaw= "mg_ControlCoinPig";
    
    
    #endregion

    #region 动态加载资源的路径

    // 金币图片
    public static string Darn_WhigCoin_Indigo= "Art/Tex/UI/jiangli1";
    // 钻石图片
    public static string Darn_Avant_Indigo_Retire= "Art/Tex/UI/jiangli4";

    #endregion
}

