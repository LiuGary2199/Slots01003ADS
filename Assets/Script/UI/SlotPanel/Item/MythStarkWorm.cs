using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MythStarkWorm : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("Text_Reward")]    public Text Firm_Temper;
[UnityEngine.Serialization.FormerlySerializedAs("Image_CheckOut")]    public GameObject Quick_NaiveSow;
[UnityEngine.Serialization.FormerlySerializedAs("Image_Lock")]    public GameObject Quick_Clay;
[UnityEngine.Serialization.FormerlySerializedAs("Button_Claim")]    public Button Pueblo_Probe;
[UnityEngine.Serialization.FormerlySerializedAs("Button_ADClaim")]    public Button Pueblo_ADProbe;
[UnityEngine.Serialization.FormerlySerializedAs("Button_Claimed")]    public Button Pueblo_Claimed;
[UnityEngine.Serialization.FormerlySerializedAs("Image_Arrow")]
    public Image[] Quick_Petal;
[UnityEngine.Serialization.FormerlySerializedAs("Sprite_ArrowArray")]    public Sprite[] Indigo_PetalArray;
[UnityEngine.Serialization.FormerlySerializedAs("_arrowIndex")]   
    public int _WearyReign;
    private int WormReign;
    private MiniBonusRewardInfo _bonusToss;

    private void Awake()
    {
        Pueblo_Probe.onClick.AddListener(() => {
            if (_bonusToss.IsLock)
            {
                SlotMiniDataManager.VasCerebral().SetMiniGameBounusReward(WormReign);
                SlotDataManager.instance.SpinDeductCash(_bonusToss.Cash);
            }
            
        });
        Pueblo_ADProbe.onClick.AddListener(() => {
            if (_bonusToss.IsLock)
            {
                ADMortise.Cerebral.MuteTemperErect((success) =>
                {
                    if (success)
                    {
                        WeftSpineDepict.VasCerebral().RapeSpine("1018", "1");
                        SlotMiniDataManager.VasCerebral().SetMiniGameBounusReward(WormReign);
                        SlotDataManager.instance.SpinDeductCash(_bonusToss.Cash);
                    }
                }, "8");
                
            }
        });
        Pueblo_Claimed.onClick.AddListener(() => {
            
        });
    }

    public void YewStarkWorm(MiniBonusRewardInfo info,int index,int arrowIndex)//(float reward,int index,bool isClaim,bool isAd,int arrowIndex)
    {
        WormReign = index;
        _bonusToss = info;
        _WearyReign = arrowIndex;
        Firm_Temper.text = info.Cash.ToString();
        //����item��ʾ
        OnBonusItemUpdate(info);
        for (int i = 0; i < Quick_Petal.Length; i++)
        {
            Quick_Petal[i].gameObject.SetActive(false);
        }
        if (index + 1 != SlotMiniDataManager.VasCerebral().GetMiniBounsInfo().Count)
        {
            int arrow = info.IsLock ? 0 : 1;
            Quick_Petal[arrowIndex].gameObject.SetActive(true);
            Quick_Petal[arrowIndex].sprite = Indigo_PetalArray[arrow];
        }
       
    }

    public void OnBonusItemUpdate(MiniBonusRewardInfo info)
    {
        _bonusToss = info;
        Pueblo_Claimed.gameObject.SetActive(info.IsClaim && info.IsLock);
        Pueblo_ADProbe.gameObject.SetActive(!info.IsClaim && info.IsAd);
        Pueblo_Probe.gameObject.SetActive(!info.IsClaim && !info.IsAd);
        Quick_NaiveSow.gameObject.SetActive(info.IsClaim);
        Quick_Clay.gameObject.SetActive(!info.IsLock);
        int arrow = info.IsLock ? 0 : 1;
        Quick_Petal[_WearyReign].sprite = Indigo_PetalArray[arrow];
        //Debug.Log(" ----  ���   " + info.IsAd + "    ------   �Ƿ���ȡ   " + info.IsClaim + "   ----  �Ƿ���� " + info.IsLock);
    }

    
    
}
