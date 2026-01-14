using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HayCarvePart : MonoBehaviour
{
    public static HayCarvePart instance;
[UnityEngine.Serialization.FormerlySerializedAs("StarText")]    public Text WearFirm;
[UnityEngine.Serialization.FormerlySerializedAs("CashText")]    public Text BossFirm;
[UnityEngine.Serialization.FormerlySerializedAs("CoinImage")]   
    public Image ColdQuick;
[UnityEngine.Serialization.FormerlySerializedAs("CoinAimaStartObj")]    public GameObject ColdThatScourLip;
[UnityEngine.Serialization.FormerlySerializedAs("StarButton")]    public Button WearPueblo;
[UnityEngine.Serialization.FormerlySerializedAs("SettingButton")]    public Button EinkornPueblo;
[UnityEngine.Serialization.FormerlySerializedAs("CollectButton")]    public Button HemlockPueblo;
    private void Awake()
    {
        instance = this;
        ComputeCenterPenal.VasCerebral().Necklace("TokenUpdate", OnTokenUpdate);
        WearPueblo.onClick.AddListener(()=> {
            if (SyntaxNail.MeBluff())
                return;
            UIChapel.VasCerebral().LowaUICajun(nameof(MythStintStarkCarve));
        });

        EinkornPueblo.onClick.AddListener(()=> {
            UIChapel.VasCerebral().LowaUICajun(nameof(MythEinkornCarve));
        });

        HemlockPueblo.onClick.AddListener(()=> {
            UIChapel.VasCerebral().LowaUICajun(nameof(MythStintZoneCarve));
        });

        if ((float)Screen.height / (float)Screen.width >= 2f)
            transform.localPosition = new Vector2(transform.localPosition.x, transform.localPosition.y - 50);
    }

  

    void Start()
    {
        //ComputeCenterPenal.GetInstance().Register(CLegacy.mg_ui_addtoken, OnCoinTextUpdate);
        OnCoinTextUpdate(null);
        YewColdQuick();
    }
    private void OnTokenUpdate(ComputeCoal obj)
    {
        BossFirm.text = LiquidNail.InjuryMyWan(SkateWishCoalMortise.VasCerebral().TaxBoss());
    }
    private void OnCoinTextUpdate(ComputeCoal obj)
    {
        //obj.valueTransform;
        BossFirm.text = LiquidNail.InjuryMyWan(SkateWishCoalMortise.VasCerebral().TaxBoss());
    }

    private void YewColdQuick()
    {
        ColdQuick.sprite = SlotDataManager.instance.GetAppleSpriteCash();
        /*SyntaxNail.IsApple() ?
        Resources.Load<Sprite>("Art/Tex/Coin/Icon_Coin_s")
        : Resources.Load<Sprite>("Art/Tex/Coin/Icon_Cash_s_1");*/
        //CoinImage.SetNativeSize();
    }

    #region ����
    public void BossRotSandstone(Transform startTransform, double num)
    {
        Transform endTransform = ColdQuick.transform;
        startTransform = startTransform == null ? ColdThatScourLip.transform : startTransform;
        float Wavy= float.Parse(BossFirm.text);
        OldSandstone(startTransform, endTransform, ColdQuick.gameObject, BossFirm, Wavy, num);
        SkateWishCoalMortise.VasCerebral().OldBoss(num);
        //ChangeNumbers(SkateWishCoalMortise.GetInstance().getToken(), num, 0.1f, CashText);
    }
   

    private void OldSandstone(Transform startTransform, Transform endTransform, GameObject icon, Text text, double textValue, double num)
    {
        if (startTransform != null)
        {
            SandstoneDeplorable.WhigGushHawk(icon, Mathf.Max((int)num, 1), startTransform, endTransform, () =>
            {
                
                double startNum = double.Parse(text.text.Replace("$", ""));
                
                double endNum = SkateWishCoalMortise.VasCerebral().TaxBoss();

                SandstoneDeplorable.LatterContent(startNum, endNum, 0.1f, BossFirm,()=> {
                   
                });
            });
        }
        else
        {
            double startNum = double.Parse(text.text.Replace("$", ""));
            //SkateWishCoalMortise.GetInstance().addToken(num);
            double endNum = SkateWishCoalMortise.VasCerebral().TaxBoss();
            SandstoneDeplorable.LatterContent(startNum, endNum, 0.1f, BossFirm, () => {

            });
        }
    }
    #endregion
}
