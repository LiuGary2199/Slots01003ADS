using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlopGameManager :MonoNighttime<FlopGameManager>
{
    public float FlopItemReward;
    protected override void Awake()
    {
        base.Awake();
        
    }

    public float GetFlopItemRewardCash()
    {
        float cash = Random.Range(1, 2) * SlotDataManager.instance.GetAppleCashOdds();
        if (SyntaxNail.MeBluff())
        {
            cash = cash * 1000;
        }
        return cash;
    }

    public void OpenMythRaceWishCarve()
    {
        UIChapel.VasCerebral().LowaUICajun(nameof(MythRaceWishCarve));
        //MythRaceWishCarve.instance.MythRaceWishCarveInit();
    }

    public void SendFlopGameItemType(LuckyChipType type)
    {
        ComputeCenterPenal.VasCerebral().Rape("SendFlopGameItemType", new ComputeCoal((int)type));
    }

    public List<LuckyChipType> FlopGameDataInit()
    {
        List<LuckyChipType> list = new List<LuckyChipType>();
        for (int i = 0; i < 4; i++)
        {
            list.Add((LuckyChipType)i);
            list.Add((LuckyChipType)i);
        }
        int random = Random.Range(1,4);
        list.Add((LuckyChipType)random);
        Shuffle(list);
        return list;
    }

    /// <summary>
    /// ϴ���㷨
    /// </summary>
    public void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1); 
            T temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

}

public enum LuckyChipType { 
    Cash,Mini,Major,Grand
}
