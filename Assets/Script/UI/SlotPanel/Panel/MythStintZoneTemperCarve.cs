using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MythStintZoneTemperCarve : VaryUICajun
{
[UnityEngine.Serialization.FormerlySerializedAs("Text_Coin")]    public Text Firm_Cold;
[UnityEngine.Serialization.FormerlySerializedAs("Image_RewardIcon")]    public Image Quick_TemperDish;
[UnityEngine.Serialization.FormerlySerializedAs("Image_Coin")]    public Image Quick_Cold;
[UnityEngine.Serialization.FormerlySerializedAs("Button_Claim")]    public Button Pueblo_Probe;
[UnityEngine.Serialization.FormerlySerializedAs("Button_TenClaim")]    public Button Pueblo_LetProbe;
[UnityEngine.Serialization.FormerlySerializedAs("Button_Close")]    public Button Pueblo_Adept;
    private double _Fathom;
    private int _WineIt;
    void Start()
    {
        Pueblo_Probe.onClick.AddListener(() =>
        {
            ADMortise.Cerebral.MuteTemperErect((success) =>
            {
                if (success)
                {
                    WeftSpineDepict.VasCerebral().RapeSpine("1009", "1");
                    VasTemper(false);
                }
                
            }, "4");
            
        });

       /* Button_TenClaim.onClick.AddListener(()=> {
            ADMortise.Instance.NoThanksAddCount();
            GetReward(false);
        });*/
        Pueblo_Adept.onClick.AddListener(()=> {
            SlotMiniDataManager.VasCerebral().ChangeSlotCardRewardCache(_WineIt, true);
            AdeptUIHoof(nameof(MythStintZoneTemperCarve));
            MythWishCarve.Instance.NaiveWindCandid();
        });

    }


    public override void Display()
    {
        base.Display();
        YewZoneToss();
    }


    public void YewZoneToss()
    {
        var data = SlotMiniDataManager.VasCerebral().GetLuckyCardIndex();
        Quick_TemperDish.sprite = HatchMortise.Instance.MythStintZoneIndigoFlush[data.id];
        _WineIt = data.id;
        Quick_Cold.sprite = SlotDataManager.instance.GetAppleSpriteCash();
        Firm_Cold.text = data.cash.ToString();
        _Fathom = data.cash;
        Debug.Log("--------------------          " + _Fathom);
    }


    private void VasTemper(bool isAd)
    {
        float cash = (float)_Fathom; //isAd ? (float)_reward :(float)_reward * 0.1f;
        SlotMiniDataManager.VasCerebral().MiniGameAddCash(cash);
        SlotMiniDataManager.VasCerebral().ChangeSlotCardRewardCache(_WineIt,isAd);
        AdeptUIHoof(nameof(MythStintZoneTemperCarve));
        //MythWishCarve.Instance.OpenFreeSpin();
        MythWishCarve.Instance.NaiveWindCandid();
    }
}
