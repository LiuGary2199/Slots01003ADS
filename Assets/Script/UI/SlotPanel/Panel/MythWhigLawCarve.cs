using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MythWhigLawCarve : VaryUICajun
{
[UnityEngine.Serialization.FormerlySerializedAs("CoinText")]    public Text ColdFirm;
[UnityEngine.Serialization.FormerlySerializedAs("Image_Coin")]    public Image Quick_Cold;
[UnityEngine.Serialization.FormerlySerializedAs("OpenButton")]    public Button AsiaPueblo;
[UnityEngine.Serialization.FormerlySerializedAs("Button_Close")]    public Button Pueblo_Adept;

    protected override void Awake()
    {
        base.Awake();
        AsiaPueblo.onClick.AddListener(OnOpenPig);
        Pueblo_Adept.onClick.AddListener(()=> {
            RaiseThe.VasCerebral().WorkOx(RaiseCold.SceneMusic.Sound_Quick7_Bgm);
            AdeptUIHoof(nameof(MythWhigLawCarve));
        });
    }

    public override void Display()
    {
        base.Display();
        WeftSpineDepict.VasCerebral().RapeSpine("1013");
        ColdFirm.text = SlotMiniDataManager.VasCerebral().CurGlodPigCash.ToString();
        Quick_Cold.sprite = SlotDataManager.instance.GetAppleSpriteCash();
        RaiseThe.VasCerebral().WorkOx(RaiseCold.SceneMusic.Sound_Piggy_Bank_Shake);
    }

    private void OnOpenPig()
    {
        RaiseThe.VasCerebral().WorkOx(RaiseCold.SceneMusic.Sound_Quick7_Bgm);
        ADMortise.Cerebral.MuteTemperErect((success) =>
        {
            if (success)
            {
                WeftSpineDepict.VasCerebral().RapeSpine("1014","1");
                Debug.Log("==============   ��ȡ��������  ��  " + SlotMiniDataManager.VasCerebral().CurGlodPigCash);
                SlotMiniDataManager.VasCerebral().MiniGameAddCash(SlotMiniDataManager.VasCerebral().CurGlodPigCash);
                SlotMiniDataManager.VasCerebral().GetGoldPigReward();
                AdeptUIHoof(nameof(MythWhigLawCarve));
            }
            
        }, "7");
       
    }
}
