using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LateCarvePart : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("List_WildText")]    public List<Text> Stay_ScanFirm;
    private List<float> _Dare_ClamTemper;
    void Start()
    {
        ComputeCenterPenal.VasCerebral().Necklace("SendBet", OnBetUpdate);
        YewScanFirmToss();
    }

    private void OnBetUpdate(ComputeCoal obj)
    {
        YewScanFirmToss();
    }

    private void YewScanFirmToss()
    {
        _Dare_ClamTemper = SlotDataManager.instance.GetMoreWildReward();
        for (int i = 0; i < _Dare_ClamTemper.Count; i++)
        {
            decimal cash = (decimal)_Dare_ClamTemper[i];
            //string str = SyntaxNail.IsApple() ? "" : "$";
            //List_WildText[i].text = str + cash.ToString("f2");
            Stay_ScanFirm[i].text = cash.ToString("f2");
        }
    }
}
