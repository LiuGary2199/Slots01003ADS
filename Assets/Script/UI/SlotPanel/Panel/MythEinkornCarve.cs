using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

public class MythEinkornCarve : VaryUICajun
{
    [UnityEngine.Serialization.FormerlySerializedAs("Button_Sound")] public Button Pueblo_Begin;
    [UnityEngine.Serialization.FormerlySerializedAs("Button_How")] public Button Pueblo_Sac;
    [UnityEngine.Serialization.FormerlySerializedAs("Button_Contact")] public Button Pueblo_Foreign;
    [UnityEngine.Serialization.FormerlySerializedAs("Button_Privacy")] public Button Pueblo_Besiege;
    [UnityEngine.Serialization.FormerlySerializedAs("Button_Close")]
    public Button Pueblo_Adept;
    [UnityEngine.Serialization.FormerlySerializedAs("Text_Sound")] public Text Firm_Begin;
    [UnityEngine.Serialization.FormerlySerializedAs("SoundSpriteArray")]
    public Sprite[] BeginIndigoFlush;
#if UNITY_IOS
    [DllImport("__Internal")] // 打开外部链接
    internal extern static void openUrl(string url);
#endif


    protected override void Awake()
    {
        base.Awake();
        Pueblo_Begin.onClick.AddListener(() =>
        {
            RaiseThe.VasCerebral().OxRaiseDecide = !RaiseThe.VasCerebral().OxRaiseDecide;
            RaiseThe.VasCerebral().HammerRaiseDecide = !RaiseThe.VasCerebral().HammerRaiseDecide;
            YewBegin();
        });
        Pueblo_Sac.onClick.AddListener(() =>
        {
            UIChapel.VasCerebral().LowaUICajun(nameof(OverirrigationCarve));
            AdeptUIHoof(nameof(MythEinkornCarve));
        });
        Pueblo_Foreign.onClick.AddListener(() =>
        {
            Uri uri = new Uri(string.Format("mailto:{0}?subject={1}", "misr5.com@gmail.com", Application.productName));//�ڶ����������ʼ��ı���
            Application.OpenURL(uri.AbsoluteUri);
            AdeptUIHoof(nameof(MythEinkornCarve));
        });
        Pueblo_Besiege.onClick.AddListener(() =>
        {
            string tempUrl = string.Format("http://idlehour.top/privacy_policy.html");
            //Application.OpenURL(tempUrl);
#if UNITY_ANDROID || UNITY_EDITOR
            Application.OpenURL(tempUrl);
#elif UNITY_IOS
       openUrl(tempUrl);
#endif
            AdeptUIHoof(nameof(MythEinkornCarve));
        });

        Pueblo_Adept.onClick.AddListener(() =>
        {
            AdeptUIHoof(nameof(MythEinkornCarve));
        });
    }

    public override void Display()
    {
        base.Display();
        YewBegin();
    }

    public void YewBegin()
    {
        Pueblo_Begin.GetComponent<Image>().sprite = RaiseThe.VasCerebral().OxRaiseDecide ? BeginIndigoFlush[0] : BeginIndigoFlush[1];
        Firm_Begin.text = RaiseThe.VasCerebral().OxRaiseDecide ? "SOUND : ON" : "SOUND : OFF";
    }
}
