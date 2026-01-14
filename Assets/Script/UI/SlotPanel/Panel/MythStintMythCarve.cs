using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MythStintMythCarve : VaryUICajun
{
[UnityEngine.Serialization.FormerlySerializedAs("List_SlotLuckyslotItem")]    public List<MythUnderwingWorm> Stay_MythUnderwingWorm;
[UnityEngine.Serialization.FormerlySerializedAs("Button_Claim")]
    public Button Pueblo_Probe;
[UnityEngine.Serialization.FormerlySerializedAs("Button_TenClaim")]    public Button Pueblo_LetProbe;

    private float _cash;
    protected override void Awake()
    {
        base.Awake();
        ComputeCenterPenal.VasCerebral().Necklace("MiniGameSlotsFinish", OnMiniGameSlotsFinish);

        Pueblo_Probe.onClick.AddListener(()=> {
            ADMortise.Cerebral.MuteTemperErect((success) =>
            {
                if (success)
                {
                    VasTemper(true);
                }
                
            }, "5");
            
        });

        Pueblo_LetProbe.onClick.AddListener(() => {
            ADMortise.Cerebral.ItHeraldRotBasin();
            VasTemper(false);
        });
    }

   
    public override void Display()
    {
        base.Display();
        StartCoroutine(nameof(WorkMarsh));
        Pueblo_Probe.gameObject.SetActive(false);
        Pueblo_LetProbe.gameObject.SetActive(false);
    }

    private void VasTemper(bool isad)
    {
        double cash = isad ? _cash : _cash * 0.1f;
        SlotMiniDataManager.VasCerebral().MiniGameAddCash(cash);
        string adid = isad ? "1" : "0";
        WeftSpineDepict.VasCerebral().RapeSpine("1010", adid, cash.ToString());
        AdeptUIHoof(nameof(MythStintMythCarve));
        //MythWishCarve.Instance.OpenFreeSpin();
        MythWishCarve.Instance.NaiveWindCandid();
    }

    private void OnMiniGameSlotsFinish(ComputeCoal obj)
    {
        Pueblo_Probe.gameObject.SetActive(true);
        //Button_TenClaim.gameObject.SetActive(true);
        StartCoroutine(nameof(ArenaLowaItADPueblo));
    }

    IEnumerator WorkMarsh()
    {
        yield return new WaitForSeconds(0.5f);
        RaiseThe.VasCerebral().WorkHammer(RaiseCold.UIMusic.Sound_SlotsRolling);
        for (int i = 0; i < Stay_MythUnderwingWorm.Count; i++)
        {
            Stay_MythUnderwingWorm[i].TenuousWormClip();
        }
        //NumberItemInit();
        float random = SlotMiniDataManager.VasCerebral().GetMiniGameSlotReward();
        _cash = random;
        // ������λС��
        string formattedNumber = random.ToString("F2");
        // ��ֳ� char ����
        char[] charArray = formattedNumber.ToCharArray();
        int index = 0;
        // ������
        foreach (char c in charArray)
        {
            if (index == 1)
            {
                Stay_MythUnderwingWorm[index].YewScorllLiquid(index, 1, (1 + index));
            }
            else
            {
                int number = c - '0';
                Stay_MythUnderwingWorm[index].YewScorllLiquid(index, number + 2, (1 + index));
            }
            index++;
        }
    }

    IEnumerator ArenaLowaItADPueblo()
    {
        Pueblo_LetProbe.gameObject.SetActive(false);
        yield return new WaitForSeconds(2f);
        Pueblo_LetProbe.gameObject.SetActive(true);
    }
}
