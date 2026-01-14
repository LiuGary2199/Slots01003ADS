using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WindCarvePart : MonoBehaviour
{
    public static WindCarvePart instance;
[UnityEngine.Serialization.FormerlySerializedAs("SpinRewardSlider")]    public Image WindTemperVagary;
[UnityEngine.Serialization.FormerlySerializedAs("List_RewardItem")]    public List<WindTemperWorm> Stay_TemperWorm;
    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        ComputeCenterPenal.VasCerebral().Necklace("SendSpinNumber", OnSpinNumberUpdate);
        WindTemperUnlike();
    }

    private void OnSpinNumberUpdate(ComputeCoal obj)
    {
        WindTemperUnlike();
    }

    public void WindTemperUnlike()
    {
        var data = SlotDataManager.instance.GetSpinRewardInfo();
        int curnumber = SlotDataManager.instance.CurSpinNumber;
        for (int i = 0; i < Stay_TemperWorm.Count; i++)
        {
            Stay_TemperWorm[i].YewWindForgeWormClip(curnumber >= data[i].SpinNumber, data[i].CashNumber, data[i].SpinNumber);
        }
         WindTemperVagary.fillAmount = curnumber / (float)SlotDataManager.instance.RewardSpinMaxNumber;
    }

}
