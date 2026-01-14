using DG.Tweening;
using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MythTemperCarve : VaryUICajun
{
    public static MythTemperCarve instance;
[UnityEngine.Serialization.FormerlySerializedAs("ClaimText")]    public Text ProbeFirm;
[UnityEngine.Serialization.FormerlySerializedAs("Button_Claim")]    public Button Pueblo_Probe;
[UnityEngine.Serialization.FormerlySerializedAs("Button_TenPercentClaim")]    public Button Pueblo_LetConcoctProbe;
[UnityEngine.Serialization.FormerlySerializedAs("Image_Win")]
    public Image Quick_Cry;
[UnityEngine.Serialization.FormerlySerializedAs("Image_Title")]    public Image Quick_Forty;
[UnityEngine.Serialization.FormerlySerializedAs("Image_Coin")]    public Image Quick_Cold;
[UnityEngine.Serialization.FormerlySerializedAs("Text_Title")]    public Text Firm_Forty;
[UnityEngine.Serialization.FormerlySerializedAs("WinSpriteArray")]
    public Sprite[] CryIndigoFlush;
[UnityEngine.Serialization.FormerlySerializedAs("TitleSpriteArray")]    public Sprite[] FortyIndigoFlush;
[UnityEngine.Serialization.FormerlySerializedAs("SpineArray")]    public GameObject[] BrickFlush;

    private float FathomLiquid;
    private int _Fish;
    private bool _UpPueblo;
    protected override void Awake()
    {
        base.Awake();
        instance = this;
    }

    public override void Display()
    {
        base.Display();
        _UpPueblo = true;
        StartCoroutine(nameof(ArenaLowaItADPueblo));
    }

    void Start()
    {
        Pueblo_Probe.onClick.AddListener(() =>
        {
            ADMortise.Cerebral.MuteTemperErect((success) =>
            {
                if (success)
                {
                    VasTemper(true);
                }
            }, "2");

        });
        Pueblo_LetConcoctProbe.onClick.AddListener(() =>
        {
            if (_UpPueblo)
            {
                VasTemper(false);
            }
        });
    }

    private void VasTemper(bool isAd)
    {
        float num = isAd ? (FathomLiquid * 2) : FathomLiquid;
        if (isAd)
        {
            WeftSpineDepict.VasCerebral().RapeSpine("1004", "1", _Fish.ToString());
            SandstoneDeplorable.LatterContent(FathomLiquid, num, 0.3f, Firm_Forty, () =>
            {
                RotAvant(num);
            });
        }
        else
        {
            ADMortise.Cerebral.ItHeraldRotBasin();
            WeftSpineDepict.VasCerebral().RapeSpine("1004", "0", _Fish.ToString());
            RotAvant(num);
        }
    }

    private void RotAvant(float num)
    {
        SlotDataManager.instance.ChangeCurSpinReward(num);
        HayCarvePart.instance.BossRotSandstone(null, num);
        AdeptUIHoof(nameof(MythTemperCarve));
        MythWishCarve.Instance.NaiveWindCandid();
    }

    public void YewTemperToss(WinRewardType type, float cash)
    {
        FathomLiquid = cash;
        _Fish = (int)type;
        Quick_Cold.sprite = SlotDataManager.instance.GetAppleSpriteCash();
        int spriteIndex = (int)type - 1;
        //Image_Win.sprite = WinSpriteArray[spriteIndex];
        Quick_Forty.sprite = FortyIndigoFlush[spriteIndex];
        //Text_Title.text = cash.ToString();
        for (int i = 0; i < BrickFlush.Length; i++)
        {
            BrickFlush[i].SetActive(i == spriteIndex);
            if (i == spriteIndex) //安卓仅切换显示动画不自动播放 需手动调用
                BrickFlush[i].GetComponent<SkeletonGraphic>().AnimationState.SetAnimation(0, "animation", false);
        }
        WorkTemperRaise(type);
        Firm_Forty.text = "0";
        LatterContent(0, FathomLiquid, 0.5f, Firm_Forty);
    }

    private void WorkTemperRaise(WinRewardType type)
    {
        switch (type)
        {
            case WinRewardType.None:
                break;
            case WinRewardType.Super:
                RaiseThe.VasCerebral().WorkHammer(RaiseCold.UIMusic.Sound_Mega_Win);
                break;
            case WinRewardType.Mega:
                RaiseThe.VasCerebral().WorkHammer(RaiseCold.UIMusic.Sound_Big_Win);
                break;
            case WinRewardType.Big:
                RaiseThe.VasCerebral().WorkHammer(RaiseCold.UIMusic.SlotsAudio_win);
                break;
            default:
                break;
        }
    }

    public void LatterContent(double startNum, double endNum, float delay, Text text, Action finish = null)
    {
        DOTween.To(() => startNum, x => text.text = LiquidNail.InjuryMyWan(x), endNum, 0.5f).SetDelay(delay).OnComplete(() =>
        {
            finish?.Invoke();
        });
    }

    IEnumerator ArenaLowaItADPueblo()
    {
        Pueblo_LetConcoctProbe.gameObject.SetActive(false);
        yield return new WaitForSeconds(2f);
        Pueblo_LetConcoctProbe.gameObject.SetActive(true);
    }
}
