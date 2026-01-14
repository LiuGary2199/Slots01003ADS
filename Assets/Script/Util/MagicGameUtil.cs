using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicGameUtil
{
    /// <summary>
    /// 获取multi系数
    /// </summary>
    /// <returns></returns>
    private static double GetMulti(RewardType type, double cumulative, MultiGroup[] multiGroup)
    {
        foreach (MultiGroup item in multiGroup)
        {
            if (item.max > cumulative)
            {
                if (type == RewardType.Cash)
                {
                    float random = Random.Range((float)FixTossThe.instance.ClipCoal.cash_random[0], (float)FixTossThe.instance.ClipCoal.cash_random[1]);
                    return item.multi * (1 + random);
                }
                else
                {
                    return item.multi;
                }
            }
        }
        return 1;
    }

    public static double GetGoldMulti()
    {
        return GetMulti(RewardType.Gold, ShipCoalMortise.VasInjury(CLegacy.Up_SubjectiveWhigCold), FixTossThe.instance.ClipCoal.gold_group);
    }

    public static double GetCashMulti()
    {
        var value = GetMulti(RewardType.Cash, ShipCoalMortise.VasInjury(CLegacy.Up_SubjectiveAvant), FixTossThe.instance.ClipCoal.cash_group);
        ShipCoalMortise.YewInjury(CLegacy.Up_SageBossBasin, value);
        return value;
    }
    public static double GetAmazonMulti()
    {
        return GetMulti(RewardType.Amazon, ShipCoalMortise.VasInjury(CLegacy.Up_SubjectiveFrance), FixTossThe.instance.ClipCoal.amazon_group);
    }
}


/// <summary>
/// 奖励类型
/// </summary>
public enum RewardType { Gold, Cash, Amazon }
