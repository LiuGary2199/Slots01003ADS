using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MythRaceWishCarve : VaryUICajun
{
    public static MythRaceWishCarve instance;
[UnityEngine.Serialization.FormerlySerializedAs("List_ChipFlopItem")]    public List<DikeRaceWorm> Stay_DikeRaceWorm;
[UnityEngine.Serialization.FormerlySerializedAs("List_FlopReward")]
    public List<RaceTemperWorm> Stay_RaceTemper;

    Dictionary<int, int> Ill_RaceCold;

    protected override void Awake()
    {
        base.Awake();
        instance = this;
        
        ComputeCenterPenal.VasCerebral().Necklace("SendFlopGameItemType", OnFlopGameItemType);

    }
    void Start()
    {

    }
    public override void Display()
    {
        base.Display();
        WeftSpineDepict.VasCerebral().RapeSpine("1006");
        MythRaceWishCarveClip();
    }

    private void OnFlopGameItemType(ComputeCoal obj)
    {
        int value = obj.CauseLag;
        if (value != 0)
        {
            if (Ill_RaceCold.ContainsKey(value))
                Ill_RaceCold[value]++;
            else
                Ill_RaceCold.Add(value, 1);
        }

        foreach (var item in Ill_RaceCold)
        {
            for (int i = 0; i < Ill_RaceCold.Count; i++)
            {
                if (i < item.Value)
                    Stay_RaceTemper[item.Key - 1].Stay_Temper[i].SetActive(true);
            }
           
            if (item.Value == 3)
            {
                AdeptUIHoof(nameof(MythRaceWishCarve));
                Debug.Log("-------------    �� �� " + (WildRewardType)(item.Key - 1) );
                UIChapel.VasCerebral().LowaUICajun(nameof(MythScanTemperCarve));
                var wilddata = SlotDataManager.instance.GetMoreWildReward();
                ComputeCoal data = new ComputeCoal();
                data.CauseLag = item.Key - 1;
                data.CauseWorth = wilddata[item.Key - 1];
                data.CauseIndium = "bonus";
                ComputeCenterPenal.VasCerebral().Rape("MiniGameWildGamePanelUpdate", data);
                
            }
        }
    }

   

    public void MythRaceWishCarveClip()
    {
        Ill_RaceCold = new Dictionary<int, int>();
        
        var flopdata = SlotDataManager.instance.GetMoreWildReward();
        for (int i = 0; i < flopdata.Count; i++)
        {
            Stay_RaceTemper[i].RaceTemperWormClip(flopdata[i]);
        }

        var chipdata = FlopGameManager.VasCerebral().FlopGameDataInit();
        for (int i = 0; i < Stay_DikeRaceWorm.Count; i++)
        {
            Stay_DikeRaceWorm[i].RaceWormClip(chipdata[i],FlopGameManager.VasCerebral().GetFlopItemRewardCash());
        }
        
    }
    
}
