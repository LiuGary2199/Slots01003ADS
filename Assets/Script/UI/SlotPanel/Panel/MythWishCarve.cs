using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MythWishCarve : VaryUICajun
{
    public static MythWishCarve Instance;
[UnityEngine.Serialization.FormerlySerializedAs("RealItemParent")]    /// <summary>
    /// ??????????????
    /// </summary>
    public Transform MassWormViolin;
    List<List<MythWishWorm>> MassExcel;
    List<List<Vector3>> MassWormDozenMob;
    int[] MassArchBasin= new int[5]; //?????????????????
[UnityEngine.Serialization.FormerlySerializedAs("FakeItemsParent")]    /// <summary>
    /// ??????
    /// </summary>
    public Transform IncaExcelViolin;
    List<List<MythWishWorm>> IncaExcel;
    List<List<Vector3>> IncaWormDozenMob;
    int[] IncaArchBasin= new int[5]; //???????????????
    int IncaArchAgo= 15; //????????????
    int WormBeak= 130;//item???
    int Hay= 390; // ????
    int Deepen= -400; // ????
    [HideInInspector] [UnityEngine.Serialization.FormerlySerializedAs("IsAnimPlaying")]public bool MeHerdTressed= false; //??????????
    //???????????��?????��????? ??????????????StopSpin_Immediately
    List<Coroutine> DigestHerdWishVirginIOn= new List<Coroutine>();
    /// <summary>
    /// ??????
    /// </summary>
    bool TrimWind= false;
    bool TrimWind_Concentrate= false;
    bool MeTrimMythHerd= false;
    /// <summary>
    /// 15?????????
    /// </summary>
    private List<SlotPieceData> Stay_MythAmongCoal;
    private Coroutine MythWormLowaDump;
    /// <summary>
    /// ???????Worm??list
    /// </summary>
    private MythWishWorm[,] _MythWishExcelFlush;

    private Dictionary<int, Queue<MythWishWorm>> _Ill_IncaMythWishWorm;
[UnityEngine.Serialization.FormerlySerializedAs("SpinButton")]
    public Button WindPueblo;
[UnityEngine.Serialization.FormerlySerializedAs("StopButton")]    public Button TrimPueblo;
[UnityEngine.Serialization.FormerlySerializedAs("FreeSpinButton")]    public Button LampWindPueblo;
[UnityEngine.Serialization.FormerlySerializedAs("CoinParent")]    public GameObject ColdViolin;
[UnityEngine.Serialization.FormerlySerializedAs("SohoShop")]    public GameObject AnewSlay;
[UnityEngine.Serialization.FormerlySerializedAs("LineCtrl")]
    public MythBluePart BluePart;
[UnityEngine.Serialization.FormerlySerializedAs("TopCtrl")]    public HayCarvePart HayPart;
[UnityEngine.Serialization.FormerlySerializedAs("MiniGameCtrl")]    public SongWishLaborPart SongWishPart;

    private int _ClamID;

    private float _SlowWindShoeWish;
    private float _FathomLowaWish;

    private bool _UpAsiaLampSongWish;
    //???spin?????gold
    private float _ToyWindWhig;
    //?????index
    private int _neetTemperReign;
    protected override void Awake()
    {
        base.Awake();
        Instance = this;
        WindPueblo.onClick.AddListener(OnSpinClick);
        TrimPueblo.onClick.AddListener(OnStopClick);
        Application.targetFrameRate = 60;
        _FathomLowaWish = 2f;
        ComputeCenterPenal.VasCerebral().Necklace("SendFreeSpinStart", OnSendFreeSpinStart);

    }



    private void Start()
    {
        _UpAsiaLampSongWish = false;
        _ClamID = SlotDataManager.instance.GetBastardsIndex();
        Stay_MythAmongCoal = new List<SlotPieceData>();
        _Ill_IncaMythWishWorm = new Dictionary<int, Queue<MythWishWorm>>();
        _MythWishExcelFlush = new MythWishWorm[3, 5];
        YewWindDyTrimJarLowa(true);
        LampWindPueblo.gameObject.SetActive(SlotDataManager.instance.IsOpenFreeSpin);
        MassExcelClip();
        IncaExcelClip();
        //SimpleMortise.GetInstance().CheckSpinNewbieOpen(SpinButton.gameObject, "NewbieSpinFinish", "Welcome to Your Wealth Journey! Just tap SPlN to win amazing reward!");

        bool isNewbie = ShipCoalMortise.VasMain("NewbieSohoFinish");
        if (!isNewbie)
            SimpleMortise.VasCerebral().NaiveWindSimpleAsia(AnewSlay.gameObject, "NewbieSohoFinish", "Click to learn how to withdraw!");
        else
        {
            isNewbie = ShipCoalMortise.VasMain("NewbieSpinFinish");
            if (!isNewbie)
                SimpleMortise.VasCerebral().NaiveWindSimpleAsia(WindPueblo.gameObject, "NewbieSpinFinish", "Welcome to Your Wealth Journey! Just tap SPlN to win amazing reward!");
        }
    }

    private void OnSendFreeSpinStart(ComputeCoal obj)
    {
        Debug.Log("===============================     ???    " + SlotDataManager.instance.IsOpenFreeMiniGame);
        _SlowWindShoeWish = 1;
        SongWishPart.SumSongWishLabor();
    }

    #region ??��???
    /// <summary>
    /// ?????????
    /// </summary>
    private void OnSpinClick()
    {
        if (MeHerdTressed) return;
        if (MythWormLowaDump != null)
        {
            StopCoroutine(MythWormLowaDump);
            MythWormLowaDump = null;
        }

        SimpleMortise.VasCerebral().NaiveSimpleAuto("NewbieSpinFinish");

        //??��???freeSpin
        if (!SlotDataManager.instance.IsOpenFreeSpin)
        {
            SlotDataManager.instance.ChangeCurSpinReward(0);
            SlotDataManager.instance.BigWinFreeSpinNumber++;
            if (ShipCoalMortise.VasMain("FirstPlaySpin"))
            {
                SlotDataManager.instance.AllSpinNumber += 1;
                var data = SlotDataManager.instance.GetCurUseBetInfo();
                float cash = SyntaxNail.MeBluff() ? data.GoldNum : data.CashNum;
                double allcash = SkateWishCoalMortise.VasCerebral().TaxBoss();
                if (allcash < cash)
                {
                    UIChapel.VasCerebral().LowaUICajun(nameof(MythADTemperCarve));
                    return;
                }
                else
                {
                    SlotDataManager.instance.SpinDeductCash(-cash);
                    WeftSpineDepict.VasCerebral().RapeSpine("1003", cash.ToString());
                }
            }
        }
        _neetTemperReign = 0;
        RaiseThe.VasCerebral().WorkHammer(RaiseCold.UIMusic.Sound_SpinButton);
        SlotDataManager.instance.IsOpenSpin = true;
        MeHerdTressed = true;
        TrimWind = false;
        TrimWind_Concentrate = false;
        //?????????
        BluePart.MythTemperBlueAuto();
        //?????????
        MythSandstoneClip();
        //???3??5????????????? ???????
        ClipConcomitant();
        //????spin????stop???
        YewWindDyTrimJarLowa(false);

        ShipCoalMortise.YewMain("FirstPlaySpin", true);

        CashOutManager.VasCerebral().AddTaskValue("SpinCount", 1);
    }

    private void OnStopClick()
    {
        if (MeTrimMythHerd) return;
        MeTrimMythHerd = true;
        //?????????? ??????????????
        if (TrimWind)
        {
            //??????????????? ?????????????? ???��????? item?????�Ǧ�??
            MythSandstoneTrim();
            return;
        }
        if (MeHerdTressed && !TrimWind) //?????? ????????????????3?��???��????????????
        {
            TrimWind = true;
            for (int i = 0; i < 5; i++)
            {
                if (IncaArchBasin[i] < IncaArchAgo - 3)
                    IncaArchBasin[i] = IncaArchAgo - 3;
            }
        }
    }
    /// <summary>
    /// ???��???????��?????item
    /// </summary>
    private void YewIncaVasTemperWorm(int j, MythWishWorm FakeItem)
    {
        if (_Ill_IncaMythWishWorm.ContainsKey(j))
        {
            if (_Ill_IncaMythWishWorm[j].Count == 3)//??????��???
            {
                _Ill_IncaMythWishWorm[j].Dequeue();
            }
        }
        else
        {
            _Ill_IncaMythWishWorm.Add(j, new Queue<MythWishWorm>());
        }
        _Ill_IncaMythWishWorm[j].Enqueue(FakeItem);
    }
    /// <summary>
    /// ??????????��???icon???????????wild
    /// </summary>
    private void YewSillyScanIncaDish()
    {
        int itemIndex = 0;
        foreach (var item in _Ill_IncaMythWishWorm)
        {
            int index = 0;//???????

            var data = item.Value;
            //????
            List<int> list = new List<int>();
            foreach (var fake in data)
            {
                if (fake.WormIndigoReign == _ClamID)
                {
                    list.Add(index);
                }
                index++;
            }

            if (list.Count == 3)
            {
                int fakeIndex = 0;
                foreach (var fakeItem in data)
                {
                    if (fakeIndex == 0)
                    {
                        fakeItem.ClipSillyScan(_ClamID, "wild", 3);
                    }
                    else
                    {
                        fakeItem.LowaDish(false, true);
                    }
                    fakeIndex++;
                }
            }
            if (list.Count == 2)
            {
                if (list[0] + 1 == list[1])
                {
                    int fakeIndex = 0;
                    foreach (var fakeItem in data)
                    {
                        if (list[0] == 0 && fakeIndex == 0)
                        {
                            fakeItem.ClipSillyScan(_ClamID, "wild", 2);
                        }
                        if (list[0] == 0 && fakeIndex == 1)
                        {
                            fakeItem.LowaDish(false, true);
                        }

                        if (list[0] == 1 && fakeIndex == 1)
                        {
                            fakeItem.ClipSillyScan(_ClamID, "wild", 2);
                        }
                        if (list[0] == 1 && fakeIndex == 2)
                        {
                            fakeItem.LowaDish(false, true);
                        }
                        fakeIndex++;
                    }
                }
            }
            itemIndex++;
        }
    }



    /// <summary>
    /// ???????��?item
    /// </summary>
    private void MythWormWhether(List<SlotPiecePositionData> data)
    {
        MythWormWhetherDeplorable(true);
        for (int i = 0; i < data.Count; i++)
        {
            MassExcel[data[i].x][data[i].y].DishHeelLowa(false);
            MassExcel[data[i].x][data[i].y].DishBrickLowa(true);
        }
    }
    /// <summary>
    /// ??15?????Mask?????true????mask
    /// </summary>
    /// <param name="isShow"></param>
    private void MythWormWhetherDeplorable(bool isShow)
    {
        int Scatter = 0;
        for (int i = 0; i < MassExcel.Count; i++)
        {
            for (int j = 0; j < MassExcel[i].Count; j++)
            {
                MassExcel[i][j].DishHeelLowa(isShow);
                MassExcel[i][j].DishBrickLowa(false);
                if (MassExcel[i][j].WormIndigoReign == 9)
                {
                    Scatter++;
                }
            }
        }

    }


    /// <summary>
    /// ???3??5????????????? ???????
    /// </summary>
    private void ClipConcomitant()
    {
        Stay_MythAmongCoal = SlotDataManager.instance.GetSlotWinData();
        int index = 0;
        for (int i = 0; i < 5; i++)
        {
            int wildIndex = 0;
            //??��?????1??2??????
            int twoWild = 0;
            List<int> list = new List<int>();
            for (int j = 0; j < 3; j++)
            {
                MythWishWorm Worm = MassExcel[i][j];
                Worm.Clip(Stay_MythAmongCoal[index].id, Stay_MythAmongCoal[index].type, index);
                Worm.gameObject.SetActive(true);
                Worm.transform.localPosition = new Vector2(Worm.transform.localPosition.x, Worm.transform.localPosition.y + 3 * WormBeak);
                _MythWishExcelFlush[j, i] = Worm;
                wildIndex = (Stay_MythAmongCoal[index].id == _ClamID) ? wildIndex + 1 : wildIndex;
                twoWild = (Stay_MythAmongCoal[index].id == _ClamID) ? twoWild + 1 : twoWild;
                if (Stay_MythAmongCoal[index].id == _ClamID)
                {
                    list.Add(j);
                }
                index++;
            }
            //?????????????
            YewSillyScanDishLowa(i, list);
        }
    }
    /// <summary>
    /// ???????????????????????????????
    /// </summary>
    /// <param name="wildIndex">??????????</param>
    /// <param name="index">????list  count= 15??index????????��??</param>
    /// <param name="x"></param>
    private void YewSillyScanDishLowa(int x, List<int> list)
    {
        SlotDataManager.instance.SetColumnWildAll(x, (list.Count == 3));
        if (list.Count == 3)
        {
            for (int k = 0; k < 3; k++)
            {
                if (k == 0)
                    _MythWishExcelFlush[k, x].ClipSillyScan(_ClamID, "wild", 3);
                else
                    _MythWishExcelFlush[k, x].LowaDish(false, true);
            }
        }
        else if (list.Count == 2)
        {
            if (list[0] + 1 == list[1])
            {
                if (list[0] == 0)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == 0)
                            _MythWishExcelFlush[k, x].ClipSillyScan(_ClamID, "wild", 2);
                        if (k == 1)
                            _MythWishExcelFlush[k, x].LowaDish(false, true);
                    }
                }
                if (list[0] == 1)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == 1)
                            _MythWishExcelFlush[k, x].ClipSillyScan(_ClamID, "wild", 2);
                        if (k == 2)
                            _MythWishExcelFlush[k, x].LowaDish(false, true);
                    }
                }
            }
        }
    }


    /// <summary>
    /// ????spin????stop???
    /// </summary>
    private void YewWindDyTrimJarLowa(bool SpinTrue)
    {
        WindPueblo.gameObject.SetActive(SpinTrue);
        TrimPueblo.gameObject.SetActive(!SpinTrue);

        //FreeSpinButton.gameObject.SetActive(SlotDataManager.instance.IsOpenFreeSpin);
    }
    // ------------------   ???????   -------------------------------
    /// <summary>
    /// ???item?????
    /// </summary>
    private void MassExcelClip()
    {
        //???????????
        MassExcel = new List<List<MythWishWorm>>();
        MassWormDozenMob = new List<List<Vector3>>();
        for (int i = 0; i < 5; i++)
        {
            MassExcel.Add(new List<MythWishWorm>());
            MassWormDozenMob.Add(new List<Vector3>());
            for (int j = 0; j < 3; j++)
            {
                MythWishWorm Worm = MassWormViolin.GetChild(i * 3 + j).GetComponent<MythWishWorm>();
                Worm.gameObject.SetActive(false);
                Worm.name = $"第{i + 1}列 第{j + 1}行";
                MassExcel[i].Add(Worm);
                MassWormDozenMob[i].Add(Worm.transform.localPosition);
            }
        }
    }
    /// <summary>
    /// ???????Worm?????
    /// </summary>
    private void IncaExcelClip()
    {
        //??????????
        IncaExcel = new List<List<MythWishWorm>>();
        IncaWormDozenMob = new List<List<Vector3>>();
        for (int i = 0; i < 5; i++)
        {
            IncaExcel.Add(new List<MythWishWorm>());
            IncaWormDozenMob.Add(new List<Vector3>());
            for (int j = 0; j < 7; j++)
            {
                MythWishWorm Worm = IncaExcelViolin.GetChild(i * 7 + j).GetComponent<MythWishWorm>();
                Worm.Clip(j, SlotDataManager.instance.GetSlotPieceInfo(j).type);
                Worm.name = $"第{i + 1}列 第{j + 1}行";
                IncaExcel[i].Add(Worm);
                IncaWormDozenMob[i].Add(Worm.transform.localPosition);
            }
        }
    }
    /// <summary>
    /// slot?????????
    /// </summary>
    private void MythSandstoneClip()
    {
        DigestHerdWishVirginIOn.Clear();
        for (int i = 0; i < 5; i++)
        {
            MassArchBasin[i] = 0;
            IncaArchBasin[i] = 0;
            for (int j = 0; j < 7; j++)
                IncaExcel[i][j].IncaLowaDishClip();
            int Reign= i;
            Coroutine DelayIE = WishMortise.VasCerebral().Arena(Reign * .2f, () =>
            {
                IncaWokDigestHerd(Reign, "开始");
            });
            DigestHerdWishVirginIOn.Add(DelayIE);
        }
    }
    /// <summary>
    /// ??slot????
    /// </summary>
    private void MythSandstoneTrim()
    {
        //??????????????? ?????????????? ???��????? item?????�Ǧ�??
        if (!TrimWind_Concentrate && MassExcel[0][0].transform.localPosition != MassWormDozenMob[0][0])
        {
            TrimWind_Concentrate = true;
            for (int i = 0; i < DigestHerdWishVirginIOn.Count; i++)
            {
                if (DigestHerdWishVirginIOn[i] != null)
                {
                    WishMortise.VasCerebral().TrimArena(DigestHerdWishVirginIOn[i]);
                    //RaiseThe.GetInstance().PlayEffect(RaiseCold.UIMusic.Sound_SlotsStop_Normal);
                }

            }
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    MythWishWorm RealItem = MassExcel[i][j];
                    RealItem.transform.DOKill();
                    RealItem.transform.localPosition = MassWormDozenMob[i][j];
                }
                for (int j = 0; j < 7; j++)
                {
                    MythWishWorm FakeItem = IncaExcel[i][j];
                    FakeItem.transform.DOKill();
                    FakeItem.transform.localPosition = IncaWormDozenMob[i][j];
                    if (j == 2 || j == 3 || j == 4)
                    {
                        MythWishWorm RealItem = MassExcel[i][j - 2];
                        FakeItem.AutoDish(j, RealItem.WormCold);
                        YewIncaVasTemperWorm(i, FakeItem);
                    }
                }
            }
            RaiseThe.VasCerebral().TrimHammer(RaiseCold.UIMusic.Sound_SlotsRolling);
        }
    }


    /// <summary>
    /// ????????? ?????????? ??????????N?? ???????
    /// </summary>
    private void IncaWokDigestHerd(int Index, string AnimType)
    {
        float AnimTime = 0;
        Ease AnimEase = Ease.Linear;
        if (AnimType == "开始")
        {
            AnimTime = 0.15f;
            AnimEase = Ease.InSine;
            RaiseThe.VasCerebral().WorkHammer(RaiseCold.UIMusic.Sound_SlotsRolling);
        }
        else if (AnimType == "持续")
        {
            AnimTime = 0.05f;
            AnimEase = Ease.Linear;
        }
        else if (AnimType == "结束")
        {
            AnimTime = 0.15f;
            AnimEase = Ease.OutBack;
            RaiseThe.VasCerebral().WorkHammer(RaiseCold.UIMusic.Sound_SlotsStop_Normal);
        }
        for (int i = 0; i < 7; i++)
        {
            MythWishWorm Worm = IncaExcel[Index][i];
            Worm.transform.DOLocalMoveY(Worm.transform.localPosition.y - WormBeak, AnimTime).SetEase(AnimEase);
        }
        Coroutine DelayIE = WishMortise.VasCerebral().Arena(AnimTime, () =>
        {
            for (int i = 0; i < 7; i++)
            {
                MythWishWorm Worm = IncaExcel[Index][i];
                if (Worm.transform.localPosition.y < Deepen) //??????????? ??????? ???????
                {
                    Worm.transform.localPosition = new Vector2(Worm.transform.localPosition.x, Hay);
                    Worm.Clip(i, Worm.WormCold);
                    break;
                }
            }

            if (AnimType == "开始")
                IncaWokDigestHerd(Index, "持续");
            else if (AnimType == "持续")
            {
                IncaArchBasin[Index]++;
                if (IncaArchBasin[Index] < IncaArchAgo)
                    IncaWokDigestHerd(Index, "持续");
                else
                    IncaWokDigestHerd(Index, "结束");

                //???????????????????2??  ???????????��???
                if (IncaArchBasin[Index] == IncaArchAgo - 2)
                    MassWokDigestHerd(Index, "持续");
            }
            else if (AnimType == "结束" && Index == 4)
            {
                RaiseThe.VasCerebral().TrimHammer(RaiseCold.UIMusic.Sound_SlotsRolling);
            }
        });
        DigestHerdWishVirginIOn.Add(DelayIE);
    }

    /// <summary>
    /// ????????????????
    /// </summary>
    private void MassSandstoneOak()
    {
        MassWorkHerdReign++;
        if (MassWorkHerdReign >= 5)
        {
            WishMortise.VasCerebral().Arena(0.5f, () =>
            {
                MeHerdTressed = false;
                MeTrimMythHerd = false;
                MassWorkHerdReign = 0;
                YewSillyScanIncaDish();
                RecurMatrix.Anvil("----------------------   ????  -------------------");
                MythWishCandid();
            });
        }
    }

    private void MythWishCandid()
    {

        SlotPieceData[,] tempdata = SlotDataManager.instance.GetThreeRowFiveColArray(Stay_MythAmongCoal);
        Dictionary<int, AwardWinningData> data = SlotDataManager.instance.CheckLineDataWin(tempdata, out Dictionary<int, List<SlotPiecePositionData>> dic_Reward);
        foreach (var item in data)
        {
            RecurMatrix.Anvil("    ??    ?? ?? " + item.Key + "   ????    ID??  " + item.Value.WinItemData.id + "   ??????  " + item.Value.WinNumber);
        }
        _ToyWindWhig = 0;
        float oddGold = 0;
        _SlowWindShoeWish = 1.5f;
        if (data.Count > 0)
        {
            BluePart.MythTemperBlueLowa(data);
            MythWormLowaDump = StartCoroutine(ArchWhetherMythWorm(dic_Reward));
            _SlowWindShoeWish = _SlowWindShoeWish + dic_Reward.Count * _FathomLowaWish;
            _ToyWindWhig = SlotDataManager.instance.GetSlotRewardGold(data);
            RecurMatrix.Anvil("    ??    ????? ?? " + _ToyWindWhig, 10);
        }
        else
        {
            ScanSandstoneWork();
        }
        //?????????????????
        WinRewardType bigType = SlotDataManager.instance.CheckRewardBigWin(_ToyWindWhig);
        RecurMatrix.Anvil("     ????  ??  " + (data.Count > 0) + "   ??????  ?? " + bigType);

        if (!SlotDataManager.instance.IsOpenFreeSpin)
        {
            //???????
            SlotDataManager.instance.SlotBastardsWeightsUpdate((data.Count > 0) && (int)bigType >= (int)WinRewardType.Big);
        }

        //??bet????
        SlotDataManager.instance.OnChangeBet(0);
        SlotDataManager.instance.ChangeSpinNumberUpdate();
        SlotDataManager.instance.IsOpenSpin = false;
        NaiveWindCandid();
    }


    public void NaiveWindCandid()
    {
        _neetTemperReign++;
        if (_neetTemperReign == 1)
        {
            WorkStarkHerd();
        }
        else if (_neetTemperReign == 2)
        {
            WorkIsotopeHerd();
        }
        else if (_neetTemperReign == 3)
        {
            SlotDataManager.instance.OpenBonusPanel();
        }
        else if (_neetTemperReign == 4)
        {
            //?????��???????
            SlotDataManager.instance.GetWildReward();
        }
        else if (_neetTemperReign == 5)
        {
            //?????????????????
            WinRewardType bigType = SlotDataManager.instance.CheckRewardBigWin(_ToyWindWhig);
            if (_ToyWindWhig > 0)
            {
                float oddGold = _ToyWindWhig * SlotDataManager.instance.GetCurUseBetInfo().OddsNum;
                if ((int)bigType >= (int)WinRewardType.Big && !SlotDataManager.instance.IsOpenFreeSpin)
                {
                    UIChapel.VasCerebral().LowaUICajun(nameof(MythTemperCarve));
                    MythTemperCarve.instance.YewTemperToss(bigType, oddGold);
                }
                else
                {
                    SlotDataManager.instance.ChangeCurSpinReward(oddGold);
                    HayPart.BossRotSandstone(ColdViolin.transform, oddGold);
                    NaiveWindCandid();
                }
            }
            else
            {
                NaiveWindCandid();
            }
        }
        else if (_neetTemperReign == 6)
        {
            if (SlotDataManager.instance.IsOpenFreeMiniGame)
            {
                SongWishPart.StripeSongWish();
            }
            else
            {
                NaiveWindCandid();
            }
        }
        else
        {
            AsiaLampWind();
        }

    }
    /// <summary>
    /// ????????
    /// </summary>
    private void ScanSandstoneWork()
    {
        int wildIndex = 0;

        //??????????
        for (int i = 0; i < MassExcel.Count; i++)
        {
            for (int j = 0; j < MassExcel[i].Count; j++)
            {
                if (MassExcel[i][j].MeSillyScan)
                {
                    wildIndex++;
                }
            }
        }
        if (wildIndex >= 15)
        {
            foreach (var item in MassExcel)
            {
                for (int i = 0; i < item.Count; i++)
                {
                    if (item[i].MeSillyScan && item[i]._ClamReign == 3)
                    {
                        item[i].ScanBrickWork();
                    }
                }
            }
        }
    }



    private void WorkStarkHerd()
    {
        bool isOpen = false;
        for (int i = 0; i < MassExcel.Count; i++)
        {
            for (int j = 0; j < MassExcel[i].Count; j++)
            {
                if (MassExcel[i][j].WormIndigoReign == 10)
                {
                    MassExcel[i][j].WorkStarkDishRagHerd();
                    isOpen = true;
                }
            }
        }
        if (isOpen)
        {
            StartCoroutine(nameof(StarkLatterUnlike));
        }

        float Cord= isOpen ? 1.5f : 0.5f;
        StartCoroutine(ArenaRagHerd(Cord));
    }

    IEnumerator StarkLatterUnlike()
    {
        yield return new WaitForSeconds(3);
        SlotDataManager.instance.ChangeBonusUpdate();
    }

    private void WorkIsotopeHerd()
    {
        int Scatter = 0;
        for (int i = 0; i < MassExcel.Count; i++)
        {
            for (int j = 0; j < MassExcel[i].Count; j++)
            {
                if (MassExcel[i][j].WormIndigoReign == 9)
                {
                    Scatter += 1;
                }
            }
        }

        if (Scatter >= 3)
        {
            foreach (var item in MassExcel)
            {
                for (int i = 0; i < item.Count; i++)
                {
                    if (item[i].WormIndigoReign == 9)
                    {
                        item[i].IsotopeBrickWork();
                    }
                }
            }
        }
        StartCoroutine(ArenaRagHerd(0.5f));
    }

    IEnumerator ArenaRagHerd(float time)
    {

        yield return new WaitForSeconds(time);
        NaiveWindCandid();
    }
    /// <summary>
    /// ????freespin
    /// </summary>
    public void AsiaLampWind()
    {
        if (SlotDataManager.instance.IsOpenFreeMiniGame)
        {
            SongWishPart.SumSongWishLabor();
        }
        if (SlotDataManager.instance.FreeSpinNumber <= 0 && SlotDataManager.instance.IsOpenFreeSpin)
        {
            SlotDataManager.instance.IsOpenFreeSpin = false;
            SlotDataManager.instance.IsOpenFreeMiniGame = false;
            UIChapel.VasCerebral().LowaUICajun(nameof(MythLampWindCandidCarve));
            MythLampWindCandidCarve.Instance.YewWindCandidHiccup(() =>
            {

                SongWishPart.SongWishLaborAuto();
                //????spin????stop???
                YewWindDyTrimJarLowa(true);
                LampWindPueblo.gameObject.SetActive(SlotDataManager.instance.IsOpenFreeSpin);
                RaiseThe.VasCerebral().WorkOx(RaiseCold.SceneMusic.Sound_Quick7_Bgm);
                // if (!ShipCoalMortise.GetBool("FirtSlotRateUsPanel") && !SyntaxNail.IsApple())
                // {
                //     ShipCoalMortise.SetBool("FirtSlotRateUsPanel", true);
                //     UIChapel.GetInstance().ShowUIForms(nameof(MythAbleToCarve));
                // }

            });
        }
        if (SlotDataManager.instance.IsOpenFreeSpin)
        {
            StartCoroutine(nameof(LampWindAlarm));
        }
        else
        {
            // SimpleMortise.GetInstance().CheckSpinNewbieOpen(SohoShop.gameObject, "NewbieSohoFinish", "Congratulations! You can cash outyour winnings once you reach the goal!");
            YewWindDyTrimJarLowa(true);
        }
    }

    IEnumerator LampWindAlarm()
    {
        //freespin??????????????????????0.5f
        _SlowWindShoeWish = 0.5f;// _freeSpinWaitTime > 3 ? 3 : _freeSpinWaitTime;
        yield return new WaitForSeconds(_SlowWindShoeWish);
        if (SlotDataManager.instance.IsOpenFreeSpinPanel)
        {
            LampWindPueblo.gameObject.SetActive(SlotDataManager.instance.IsOpenFreeSpin);
            SlotDataManager.instance.IsOpenFreeSpinPanel = false;
            UIChapel.VasCerebral().LowaUICajun(nameof(MythLampWindCarve));
            MythLampWindCarve.Instance.YewLampHiccup(() =>
            {
                OnSpinClick();
                SlotDataManager.instance.ChangeFreeSpinNumber();
                SlotDataManager.instance.IsOpenFreeMiniGame = true;
                RecurMatrix.Anvil("    ---------  FreeSpinNumber ??????  ??   " + SlotDataManager.instance.FreeSpinNumber);
            });
            yield break;
        }
        OnSpinClick();
        SlotDataManager.instance.ChangeFreeSpinNumber();
        RecurMatrix.Anvil("    ---------  FreeSpinNumber ??????  ??   " + SlotDataManager.instance.FreeSpinNumber);
    }

    /// <summary>
    /// ??????????��?item
    /// </summary>
    IEnumerator ArchWhetherMythWorm(Dictionary<int, List<SlotPiecePositionData>> dic_Reward)
    {
        int index = 0;
        List<List<SlotPiecePositionData>> list = new();
        foreach (var item in dic_Reward)
        {
            list.Add(item.Value);
        }
        while (true)
        {
            MythWormWhether(list[index]);
            index++;
            if (index >= list.Count)
            {
                yield return new WaitForSeconds(_FathomLowaWish);
                index = 0;
                //SlotItemDisplayController(false);
            }
            yield return new WaitForSeconds(_FathomLowaWish);
        }
    }

    private int MassWorkHerdReign= 0;
    /// <summary>
    /// ????��??? ???????????????? ????????????
    /// </summary>
    private void MassWokDigestHerd(int Index, string AnimType)
    {
        float AnimTime = 0;
        Ease AnimEase = Ease.Linear;
        if (AnimType == "持续")
        {
            AnimTime = 0.05f;
            AnimEase = Ease.Linear;
        }
        else if (AnimType == "结束")
        {
            AnimTime = 0.15f;
            AnimEase = Ease.OutBack;
        }
        for (int i = 0; i < 3; i++)
        {
            int IndexI = i;
            MythWishWorm Worm = MassExcel[Index][i];
            Worm.transform.DOLocalMoveY(Worm.transform.localPosition.y - WormBeak, AnimTime).SetEase(AnimEase).OnUpdate(() =>
            {
                //????????? ????????????????????????? ??????????????? ????????????? ??????��????????????
                for (int j = 0; j < 7; j++)
                {
                    MythWishWorm FakeItem = IncaExcel[Index][j];
                    if (Mathf.Abs(Worm.transform.position.y - FakeItem.transform.position.y) < .5f)
                    {
                        FakeItem.AutoDish(Worm.WormIndigoReign, Worm.WormCold);
                        YewIncaVasTemperWorm(Index, FakeItem);
                    }
                }
            });

        }
        Coroutine DelayIE = WishMortise.VasCerebral().Arena(AnimTime, () =>
        {
            if (AnimType == "持续")
            {
                MassArchBasin[Index]++;
                if (MassArchBasin[Index] < 2)
                    MassWokDigestHerd(Index, "持续");
                else
                    MassWokDigestHerd(Index, "结束");
            }
            else if (AnimType == "结束")
            {
                MassSandstoneOak();
            }
        });
        DigestHerdWishVirginIOn.Add(DelayIE);
    }
    #endregion


}
