using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MythLampWindCarve : VaryUICajun
{
    public static MythLampWindCarve Instance;
[UnityEngine.Serialization.FormerlySerializedAs("Text_FreeNumber")]    public Text Firm_LampLiquid;
[UnityEngine.Serialization.FormerlySerializedAs("Button_AddNumber")]    public Button Pueblo_RotLiquid;
[UnityEngine.Serialization.FormerlySerializedAs("Button_Close")]    public Button Pueblo_Adept;
[UnityEngine.Serialization.FormerlySerializedAs("FreeAction")]
    public Action LampHiccup;
    protected override void Awake()
    {
        base.Awake();
        Instance = this;
    }

    public override void Display()
    {
        base.Display();
        RaiseThe.VasCerebral().WorkHammer(RaiseCold.UIMusic.Sound_Freespin_Start);
        //StartCoroutine(nameof(DelayOpenFreeSpin));
        Firm_LampLiquid.text = SlotDataManager.instance.FreeSpinNumber.ToString();
        StartCoroutine(nameof(ArenaLowaItADPueblo));
    }

    private void Start()
    {
        Pueblo_RotLiquid.onClick.AddListener(()=> {
            ADMortise.Cerebral.MuteTemperErect((success) =>
            {
                if (success)
                {
                    
                    SlotDataManager.instance.FreeSpinNumber = SlotDataManager.instance.FreeSpinNumber + 4;
                    WeftSpineDepict.VasCerebral().RapeSpine("1008", "1", SlotDataManager.instance.FreeSpinNumber.ToString() );
                    LampHiccup?.Invoke();
                    RaiseThe.VasCerebral().WorkOx(RaiseCold.SceneMusic.Sound_Quick7_Freespin_BGM);
                    RapeLampWindScour();
                    AdeptUIHoof(nameof(MythLampWindCarve));
                }
            }, "11");
        });

        Pueblo_Adept.onClick.AddListener(() => {
            LampHiccup?.Invoke();
            RaiseThe.VasCerebral().WorkOx(RaiseCold.SceneMusic.Sound_Quick7_Freespin_BGM);
            RapeLampWindScour();
            WeftSpineDepict.VasCerebral().RapeSpine("1008", "1", SlotDataManager.instance.FreeSpinNumber.ToString());
            AdeptUIHoof(nameof(MythLampWindCarve));
        });
    }

    public void YewLampHiccup(Action action)
    {
        LampHiccup = action;
    }

    public void RapeLampWindScour()
    {
        ComputeCenterPenal.VasCerebral().Rape("SendFreeSpinStart", null);
    }

    IEnumerator ArenaAsiaLampWind()
    {
        yield return new WaitForSeconds(2f);
        AdeptUIHoof(nameof(MythLampWindCarve));
    }

    IEnumerator ArenaLowaItADPueblo()
    {
        Pueblo_Adept.gameObject.SetActive(false);
        yield return new WaitForSeconds(2f);
        Pueblo_Adept.gameObject.SetActive(true);
    }
}
