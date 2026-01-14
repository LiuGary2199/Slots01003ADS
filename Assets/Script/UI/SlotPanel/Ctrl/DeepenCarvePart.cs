using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DeepenCarvePart : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("CoinText")]    public Text ColdFirm;
[UnityEngine.Serialization.FormerlySerializedAs("ChipText")]    public Text DikeFirm;
[UnityEngine.Serialization.FormerlySerializedAs("CoinImage")]    public Image ColdQuick;
[UnityEngine.Serialization.FormerlySerializedAs("SubButton")]    public Button SeaPueblo;
[UnityEngine.Serialization.FormerlySerializedAs("AddButton")]    public Button RotPueblo;
[UnityEngine.Serialization.FormerlySerializedAs("MaxBetButton")]    public Button AgoJoyPueblo;
[UnityEngine.Serialization.FormerlySerializedAs("Button_Pig")]    public Button Pueblo_Law;
[UnityEngine.Serialization.FormerlySerializedAs("Button_Cash")]    public Button Pueblo_Boss;
[UnityEngine.Serialization.FormerlySerializedAs("GoldPigObj")]
    public GameObject WhigLawLip;
[UnityEngine.Serialization.FormerlySerializedAs("Text_GoldText")]    public Text Firm_GoldFirm;
    private void Start()
    {
        SeaPueblo.onClick.AddListener(OnSubClick);
        RotPueblo.onClick.AddListener(OnAddClick);
        AgoJoyPueblo.onClick.AddListener(OnMaxBetClick);
        Pueblo_Law.onClick.AddListener(OnGoldPig);
        Pueblo_Boss.onClick.AddListener(() =>
        {
            SimpleMortise.VasCerebral().NaiveSimpleAuto("NewbieSohoFinish");
            //UIChapel.GetInstance().ShowUIForms(nameof(CashOutPanel));
        });
        // ComputeCenterPenal.GetInstance().Register("TokenUpdate", OnCoinTextUpdate);

        ComputeCenterPenal.VasCerebral().Necklace("SendBet", OnBetUpdate);
        ComputeCenterPenal.VasCerebral().Necklace("CurSpinRewardUpdate", OnCurSpinRewardUpdate);
        ComputeCenterPenal.VasCerebral().Necklace("GlodPigTime", OnGlodPigTime);
        //OnCoinTextUpdate(null);
        YewColdQuick();
        OnBetUpdate(null);
        ColdFirm.text = "0";
        WhigLawLip.SetActive(SlotMiniDataManager.VasCerebral().IsOpenGoldPig);
        //Button_Cash.gameObject.SetActive(!SyntaxNail.IsApple());
    }


    private void OnGlodPigTime(ComputeCoal obj)
    {
        WhigLawLip.SetActive(SlotMiniDataManager.VasCerebral().IsOpenGoldPig);
        Firm_GoldFirm.text = obj.CauseIndium;
    }

    private void OnCurSpinRewardUpdate(ComputeCoal obj)
    {
        if (obj == null) return;
        float endNum = obj.CauseWorth;
        if (endNum == 0)
        {
            ColdFirm.text = "0";
        }
        else
        {
            //CoinText.text = LiquidNail.DoubleToStr(SkateWishCoalMortise.GetInstance().getToken());
            float startNum = float.Parse(ColdFirm.text.Replace("$", ""));
            LatterContent(startNum, endNum, 0.1f, ColdFirm);
        }
    }

    private void OnBetUpdate(ComputeCoal obj)
    {
        var data = SlotDataManager.instance.GetCurUseBetInfo();
        float num = SyntaxNail.MeBluff() ? data.GoldNum : data.CashNum;
        DikeFirm.text = num.ToString();
    }

    /* private void OnCoinTextUpdate(ComputeCoal obj)
     {
         if (obj == null) return;
         double endNum = obj.valueDouble;
         //CoinText.text = LiquidNail.DoubleToStr(SkateWishCoalMortise.GetInstance().getToken());
         double startNum = double.Parse(CoinText.text.Replace("$", ""));
         ChangeNumbers(startNum, endNum, 0.1f, CoinText);
     }*/

    public void LatterContent(double startNum, double endNum, float delay, Text text, Action finish = null)
    {
        DOTween.To(() => startNum, x => text.text = LiquidNail.InjuryMyWan(x), endNum, 0.5f).SetDelay(delay).OnComplete(() =>
        {
            finish?.Invoke();
        });
    }

    private void OnSubClick()
    {
        SlotDataManager.instance.OnBetUpdate(false);
    }

    private void OnAddClick()
    {
        SlotDataManager.instance.OnBetUpdate(true);
    }

    private void OnMaxBetClick()
    {
        SlotDataManager.instance.OnChangeBet(2);
    }

    private void OnGoldPig()
    {
        UIChapel.VasCerebral().LowaUICajun(nameof(MythWhigLawCarve));
    }


    private void YewColdQuick()
    {
        ColdQuick.sprite = SlotDataManager.instance.GetAppleSpriteCash();
        /* SyntaxNail.IsApple() ?
         Resources.Load<Sprite>("Art/Tex/Coin/Icon_Coin_s")
         : Resources.Load<Sprite>("Art/Tex/Coin/Icon_Cash_s_1");*/
        ColdQuick.SetNativeSize();
    }
}
