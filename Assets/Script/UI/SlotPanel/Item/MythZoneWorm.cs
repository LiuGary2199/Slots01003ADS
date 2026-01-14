using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MythZoneWorm : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("Button_Claim")]    public Button Pueblo_Probe;
[UnityEngine.Serialization.FormerlySerializedAs("Button_Collected")]    public Button Pueblo_Correlate;
[UnityEngine.Serialization.FormerlySerializedAs("Text_Cash")]    public Text Firm_Boss;
[UnityEngine.Serialization.FormerlySerializedAs("Image_Coin")]    public Image Quick_Cold;
[UnityEngine.Serialization.FormerlySerializedAs("Image_Cash")]    public Image Quick_Boss;
[UnityEngine.Serialization.FormerlySerializedAs("Image_Bg")]
    public GameObject Quick_Ox;
[UnityEngine.Serialization.FormerlySerializedAs("Image_UnKnow")]    public GameObject Quick_UnRich;

    private double _cash;
    private int _WineIt;
    private void Start()
    {
        Pueblo_Probe.onClick.AddListener(()=> {
            ADMortise.Cerebral.MuteTemperErect((success) =>
            {
                if (success)
                {
                    WeftSpineDepict.VasCerebral().RapeSpine("1016", "1");
                    SlotMiniDataManager.VasCerebral().MiniGameAddCash(_cash);
                    SlotMiniDataManager.VasCerebral().ChangeSlotCardRewardCache(_WineIt, false);
                    Pueblo_Probe.gameObject.SetActive(false);
                    Pueblo_Correlate.gameObject.SetActive(true);
                }

            }, "9");
        });

        Pueblo_Correlate.onClick.AddListener(()=> { 
        
        });
    }

    public void YewMythZoneWormToss(int index,bool isLock,bool isHave,double cash)
    {
        _WineIt = index;
        _cash = cash;
        Quick_Ox.SetActive(isLock);
        Quick_UnRich.SetActive(!isLock);
        Firm_Boss.text = cash.ToString("0.##");
        Quick_Boss.sprite = SlotDataManager.instance.GetAppleSpriteCash();
        if (isLock)
        {
            Pueblo_Probe.gameObject.SetActive(isHave);
            Pueblo_Correlate.gameObject.SetActive(!isHave);
            if (index < HatchMortise.Instance.MythStintZoneIndigoFlush.Length)
            {
                Quick_Cold.sprite = HatchMortise.Instance.MythStintZoneIndigoFlush[index];
            }
        }
        
    }
}
