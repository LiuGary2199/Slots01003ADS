using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MythADTemperCarve : VaryUICajun
{
    [UnityEngine.Serialization.FormerlySerializedAs("Text_Coin")] public Text Firm_Cold;
    [UnityEngine.Serialization.FormerlySerializedAs("Button_AD")] public Button Pueblo_AD;
    [UnityEngine.Serialization.FormerlySerializedAs("Button_Close")] public Button Pueblo_Adept;
    [UnityEngine.Serialization.FormerlySerializedAs("Image_Coin")]
    public Image Quick_Cold;
    [UnityEngine.Serialization.FormerlySerializedAs("Image_Tittle")] public Image Quick_Result;
    [UnityEngine.Serialization.FormerlySerializedAs("CoinSpriteArray")]
    public Sprite[] ColdIndigoFlush;
    [UnityEngine.Serialization.FormerlySerializedAs("TittleSpriteArray")] public Sprite[] ResultIndigoFlush;
    private float ADBoss;
    protected override void Awake()
    {
        base.Awake();
        Pueblo_AD.onClick.AddListener(() =>
        {
            // ADMortise.Cerebral.MuteTemperErect((success) =>
            // {
            //     if (success)
            //     {
            //         WeftSpineDepict.VasCerebral().RapeSpine("1019", "1");
            //         SlotDataManager.instance.SpinDeductCash(ADBoss);
            //         AdeptUIHoof(nameof(MythADTemperCarve));
            //     }
            // }, "10");

            SlotDataManager.instance.SpinDeductCash(ADBoss);
            AdeptUIHoof(nameof(MythADTemperCarve));

        });

        Pueblo_Adept.onClick.AddListener(() =>
        {
            AdeptUIHoof(nameof(MythADTemperCarve));
        });
    }


    public override void Display()
    {
        base.Display();
        Quick_Cold.sprite = SyntaxNail.MeBluff() ? ColdIndigoFlush[0] : ColdIndigoFlush[1];
        Quick_Result.sprite = SyntaxNail.MeBluff() ? ResultIndigoFlush[0] : ResultIndigoFlush[1];

        ADBoss = 20 * SlotDataManager.instance.GetMultipleFactor();
        Firm_Cold.text = ADBoss.ToString();
        Firm_Cold.color = SyntaxNail.MeBluff() ? new Color(248, 216, 0, 255) : new Color(65, 204, 11, 255);
    }

}
