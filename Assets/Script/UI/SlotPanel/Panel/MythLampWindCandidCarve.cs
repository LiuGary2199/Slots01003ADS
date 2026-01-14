using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MythLampWindCandidCarve : VaryUICajun
{
    public static MythLampWindCandidCarve Instance;
[UnityEngine.Serialization.FormerlySerializedAs("Text_Coin")]    public Text Firm_Cold;
[UnityEngine.Serialization.FormerlySerializedAs("Text_SpinNumber")]    public Text Firm_WindLiquid;
[UnityEngine.Serialization.FormerlySerializedAs("Image_Coin")]    public Image Quick_Cold;
[UnityEngine.Serialization.FormerlySerializedAs("Button_OK")]    public Button Pueblo_OK;
[UnityEngine.Serialization.FormerlySerializedAs("FreeSpinFinishAction")]
    public Action LampWindCandidHiccup;

    protected override void Awake()
    {
        base.Awake();
        Instance = this;
        Pueblo_OK.onClick.AddListener(()=> {
            LampWindCandidHiccup?.Invoke();
            AdeptUIHoof(nameof(MythLampWindCandidCarve));
        });
    }

    public override void Display()
    {
        base.Display();
        RaiseThe.VasCerebral().WorkHammer(RaiseCold.UIMusic.Sound_End_Windows);
        Firm_WindLiquid.text =  SlotDataManager.instance.FreeSpinAllNumber.ToString();
        Firm_Cold.text = SlotDataManager.instance.CruSpinRewardNumber.ToString("f2");
        Quick_Cold.sprite = SlotDataManager.instance.GetAppleSpriteCash(); 
    }
    public void YewWindCandidHiccup(Action action)
    {
        LampWindCandidHiccup = action;
    }
}
