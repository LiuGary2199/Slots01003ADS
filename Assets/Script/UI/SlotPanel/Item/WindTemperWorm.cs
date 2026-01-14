using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WindTemperWorm : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("CashObj")]    public GameObject BossLip;
[UnityEngine.Serialization.FormerlySerializedAs("FinishObj")]    public GameObject CandidLip;
[UnityEngine.Serialization.FormerlySerializedAs("CashText")]    public Text BossFirm;
[UnityEngine.Serialization.FormerlySerializedAs("SpinNumberText")]    public Text WindLiquidFirm;

    

    public void YewWindForgeWormClip(bool isLock,float cash,int number)
    {
        BossLip.GetComponent<Image>().sprite = SlotDataManager.instance.GetAppleSpriteCash();
        WindLiquidFirm.text = number.ToString();
        BossFirm.text = cash.ToString();
        BossLip.SetActive(!isLock);
        CandidLip.SetActive(isLock);
    }
   
}
