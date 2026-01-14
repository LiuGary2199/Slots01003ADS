using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MythScanTemperCarve : VaryUICajun
{
    public static MythScanTemperCarve instance;
[UnityEngine.Serialization.FormerlySerializedAs("Button_Claim")]    public Button Pueblo_Probe;
[UnityEngine.Serialization.FormerlySerializedAs("Button_ClaimNoAD")]    public Button Pueblo_ProbeNoAD;
[UnityEngine.Serialization.FormerlySerializedAs("Button_TenPercentClaim")]    public Button Pueblo_LetConcoctProbe;
[UnityEngine.Serialization.FormerlySerializedAs("Image_TitleTop")]
    public Image Quick_FortyHay;
[UnityEngine.Serialization.FormerlySerializedAs("Image_TitleJackpot")]    public Image Quick_FortyMexican;
[UnityEngine.Serialization.FormerlySerializedAs("Image_TitleBg")]    public Image Quick_FortyOx;
[UnityEngine.Serialization.FormerlySerializedAs("Image_TitleTextBg")]    public Image Quick_FortyFirmOx;
[UnityEngine.Serialization.FormerlySerializedAs("Image_Coin")]    public Image Quick_Cold;
[UnityEngine.Serialization.FormerlySerializedAs("Text_Coin")]
    public Text Firm_Cold;
[UnityEngine.Serialization.FormerlySerializedAs("TitleTopSpriteArray")]    
    //public 

    public Sprite[] FortyHayIndigoFlush;
[UnityEngine.Serialization.FormerlySerializedAs("TitleJacopotSpriteArray")]    public Sprite[] FortyFurnishIndigoFlush;
[UnityEngine.Serialization.FormerlySerializedAs("TitleTextSpriteArray")]    public Sprite[] FortyFirmIndigoFlush;
[UnityEngine.Serialization.FormerlySerializedAs("BgSpriteArray")]    public Sprite[] OxIndigoFlush;

    private float _Fathom;
    private float _Fish;
    private string _LordCold;
    private string _NoIt;
    private bool _UpPueblo;
    protected override void Awake()
    {
        base.Awake();
        ComputeCenterPenal.VasCerebral().Necklace("MiniGameWildGamePanelUpdate", OnMiniGameWildGamePanelUpdate);
        Pueblo_ProbeNoAD.onClick.AddListener(()=> {
            string id = VasWeftID();
            WeftSpineDepict.VasCerebral().RapeSpine(id, "1", _Fish.ToString());
            VasTemper(true);
        });
        Pueblo_Probe.onClick.AddListener(() => {
            ADMortise.Cerebral.MuteTemperErect((success) =>
            {
                if (success)
                {
                    string id = VasWeftID();
                    WeftSpineDepict.VasCerebral().RapeSpine(id, "1", _Fish.ToString());
                    VasTemper(true);
                }
            }, _NoIt);
        });

        Pueblo_LetConcoctProbe.onClick.AddListener(() => {
            if (_UpPueblo)
            {
                ADMortise.Cerebral.ItHeraldRotBasin();
                string id = VasWeftID();
                WeftSpineDepict.VasCerebral().RapeSpine(id, "0", _Fish.ToString());
                VasTemper(false);
                _UpPueblo = false;
            }
            
        });
    }

    public override void Display()
    {
        base.Display();
        _UpPueblo = true;
        Pueblo_ProbeNoAD.gameObject.SetActive(!ShipCoalMortise.VasMain("FirstWildReward"));
        Pueblo_Probe.gameObject.SetActive(ShipCoalMortise.VasMain("FirstWildReward"));
        Pueblo_LetConcoctProbe.gameObject.SetActive(ShipCoalMortise.VasMain("FirstWildReward"));
        if (!ShipCoalMortise.VasMain("FirstWildReward"))
        {
            ShipCoalMortise.YewMain("FirstWildReward", true);
        }
        else
        {
            StartCoroutine(nameof(ArenaLowaItADPueblo));
        }
        
    }

    private void OnMiniGameWildGamePanelUpdate(ComputeCoal obj)
    {
        ScanWishCarveClip((WildRewardType)obj.CauseLag, obj.CauseWorth,obj.CauseIndium);
    }

    public void ScanWishCarveClip(WildRewardType type,float reward,string mini)
    {
        _Fathom = reward;
        _Fish = (int)type;
        _LordCold = mini;
        Firm_Cold.text = _Fathom.ToString("f2");
        Quick_FortyHay.sprite = FortyHayIndigoFlush[(int)type];
        Quick_FortyMexican.sprite = FortyFurnishIndigoFlush[(int)type];
        Quick_FortyFirmOx.sprite = FortyFirmIndigoFlush[(int)type];
        Quick_FortyOx.sprite = OxIndigoFlush[(int)type];
        Quick_Cold.sprite = SlotDataManager.instance.GetAppleSpriteCash();
        WorkTemperRaise(type);
    }

    private string VasWeftID()
    {
        string id = "1005";
        if (_LordCold == "bonus")
        {
            id = "1007";
            _NoIt = "3";
        }
        else if (_LordCold == "wild")
        {
            id = "1005";
            _NoIt = "1";
        }
        else if (_LordCold == "wheel")
        {
            id = "1011";
            _NoIt = "6";
        }
        return id;
    }


    private void VasTemper(bool isAd)
    {
        float cash = isAd ? _Fathom : _Fathom * 0.1f;
        if (isAd)
        {
            SlotMiniDataManager.VasCerebral().MiniGameAddCash(cash);
            AdeptUIHoof(nameof(MythScanTemperCarve));
            //MythWishCarve.Instance.OpenFreeSpin();
            MythWishCarve.Instance.NaiveWindCandid();
        }
        else
        {
            SandstoneDeplorable.LatterContent(_Fathom, cash, 0.3f, Firm_Cold, () => {
                SlotMiniDataManager.VasCerebral().MiniGameAddCash(cash);
                AdeptUIHoof(nameof(MythScanTemperCarve));
                //MythWishCarve.Instance.OpenFreeSpin();
                MythWishCarve.Instance.NaiveWindCandid();
            });
        }
    }

    private void WorkTemperRaise(WildRewardType type)
    {
        switch (type)
        {
            case WildRewardType.Mini:
                RaiseThe.VasCerebral().WorkHammer(RaiseCold.UIMusic.Sound_MiniJackpot);
                break;
            case WildRewardType.Major:
                RaiseThe.VasCerebral().WorkHammer(RaiseCold.UIMusic.Sound_MajorJackpot);
                break;
            case WildRewardType.Grand:
                RaiseThe.VasCerebral().WorkHammer(RaiseCold.UIMusic.Sound_GrandJackpot);
                break;
            default:
                break;
        }
    }

    IEnumerator ArenaLowaItADPueblo()
    {
        Pueblo_LetConcoctProbe.gameObject.SetActive(false);
        yield return new WaitForSeconds(2f);
        Pueblo_LetConcoctProbe.gameObject.SetActive(true);
    }

    
}
