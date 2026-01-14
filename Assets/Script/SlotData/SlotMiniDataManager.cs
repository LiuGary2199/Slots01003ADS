using LitJson;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class SlotMiniDataManager : MonoNighttime<SlotMiniDataManager>
{
    public MiniGameInfo MiniData;

    //----------------- slotС��Ϸ -----------------//
    public bool[] MiniGameSlotAnimEnd;
    //ս���
    private string[] MiniGameBonusClaimCache;
    //ս����Ϣ
    public List<MiniBonusRewardInfo> List_MiniBonusRewardInfo;

    public long CurMiniBonusTime;

    /// <summary>
    /// �ղ�Ʒ
    /// </summary>
    public List<MiniBonusCardInfo> List_MiniCollectionCardInfo;
    // �ղ�Ʒ����
    private string[] MiniGameCardClaimCache;

    //----------------- freeSpinת��С��Ϸ -----------------//
    public List<int> List_MiniGameWheelStepCount;
    //С��Ϸtypelist��ÿ�ε�6��С��Ϸ����ͬ
    public List<int> List_MiniGameTypeData;
    public int CurMiniGameID;
    //С��Ϸ��index
    public int CurMiniGameIndex;
    //ת�̵�index
    public int CurMiniGameWheelIndex;
    //----------------- ���� -----------------//
    public bool IsOpenGoldPig
    {
        get {
            return ShipCoalMortise.VasMain("OpenGoldPig");
        }
        set {
            ShipCoalMortise.YewMain("OpenGoldPig", value);
        }
    }
    public long CurGlodPigTime;

    public double CurGlodPigCash;

    protected override void Awake()
    {
        base.Awake();
        
        List_MiniGameTypeData = new List<int>();
        List_MiniBonusRewardInfo = new List<MiniBonusRewardInfo>();
        MiniGameSlotAnimEnd = new bool[4] { false, false, false, false };
        List_MiniGameWheelStepCount = new List<int>() { 1, 2, 3, 4, 5, 4, 3, 2 };
    }


    //----------------- С��Ϸ���� -----------------//

    public void MiniDataInit()
    {
        TextAsset json = Resources.Load<TextAsset>("JsonData/MiniGameConfig");
        MiniData = JsonMapper.ToObject<MiniGameInfo>(json.text);
        Debug.Log("MiniJson == " + json);

        MiniGameBonusClaimDataInit();
       
        CheckBonusTimeThreeDays();
        if (IsOpenGoldPig)
        {
            CheckGoldPigTime();
        }
        for (int i = 0; i <  MiniData.data.LuckyCardsData.Count; i++)
        {
            var data = MiniData.data.LuckyCardsData[i];
            data.cash = data.cash * SlotDataManager.instance.GetMultipleFactor();
        }
        SlotCardRewardCacheInit();
    }

 

    //----------------- slotС��Ϸ -----------------//
    /// <summary>
    /// �޸�С��Ϸslot����
    /// </summary>
    public void ChangeMiniGameSlotPlayAnimEnd(int index,bool isend)
    {
        if (index >= MiniGameSlotAnimEnd.Length) return;
        MiniGameSlotAnimEnd[index] = isend;

        int endIndex = 0;
        for (int i = 0; i < MiniGameSlotAnimEnd.Length; i++)
        {
            if (MiniGameSlotAnimEnd[i])
            {
                endIndex += 1;
            }
        }
        if (endIndex >= 4)
        {
            RaiseThe.VasCerebral().TrimHammer(RaiseCold.UIMusic.Sound_SlotsRolling);
            RaiseThe.VasCerebral().WorkHammer(RaiseCold.UIMusic.Sound_Chest_Get);
            Debug.Log("-----------  ��ý���");
            StartCoroutine(nameof(SendMiniGameSlotReward));
        }
    }

    IEnumerator SendMiniGameSlotReward()
    {
        yield return new WaitForSeconds(0.5f);
        ComputeCenterPenal.VasCerebral().Rape("MiniGameSlotsFinish", null);
    }

    public float GetMiniGameSlotReward()
    {
        MiniGameSlotAnimEnd = new bool[4] { false, false, false, false };
        return Random.Range(0.1f, 9.99f); 
    }

    //----------------- ս�� -----------------//

    public List<MiniBonusRewardInfo> GetMiniBounsInfo()
    {
        return List_MiniBonusRewardInfo;
    }
    /// <summary>
    /// ս���Ƿ���ȡ��0δ��ȡ/δ������1��ȡ/������ 
    /// ��0��0��ǰ���ǽ�������������ȡ
    /// </summary>
    public void MiniGameBonusClaimDataInit()
    {
        MiniGameBonusClaimCache = ShipCoalMortise.VasIndiumFlush("BonusItemInfo");
        if (MiniGameBonusClaimCache.Length == 0)
        {
            MiniGameBonusClaimCache = new string[MiniData.data.LuckyBonusData.Count];
            for (int i = 0; i < MiniData.data.LuckyBonusData.Count; i++)
            {
                MiniGameBonusClaimCache[i] = i == 0 ? "1,0" :"0,0";
            }
            ShipCoalMortise.YewIndiumFlush("BonusItemInfo", MiniGameBonusClaimCache);
        }
        MiniGameBonusRewardInit();
    }
    /// <summary>
    /// ����list��ʼ��
    /// </summary>
    public void MiniGameBonusRewardInit()
    {
        for (int i = 0; i < MiniData.data.LuckyBonusData.Count; i++)
        {
            var data = MiniData.data.LuckyBonusData[i];
            string[] tempstr = MiniGameBonusClaimCache[i].Split(',');
            int locknum = int.Parse(tempstr[0]);
            int claimnum = int.Parse(tempstr[1]);
            List_MiniBonusRewardInfo.Add(new MiniBonusRewardInfo(data.id, data.cash * SlotDataManager.instance.GetMultipleFactor(), (data.Ad == 1), (locknum == 1), (claimnum == 1)));
        }
        ChangeBonusRewardCache();
        ComputeCenterPenal.VasCerebral().Rape("MiniGameBounusItemUpdate", null);
    }

    /// <summary>
    /// ����ս����ȡ����Ϣ  0δ��ȡ��1��ȡ
    /// </summary>
    public void SetMiniGameBounusReward(int index)
    {
        for (int i = 0; i < List_MiniBonusRewardInfo.Count; i++)
        {
            if (i == index)
            {
                if (i + 1 < List_MiniBonusRewardInfo.Count)
                {
                    List_MiniBonusRewardInfo[i + 1].IsLock = true;
                }
                List_MiniBonusRewardInfo[i].IsLock = true;
                List_MiniBonusRewardInfo[i].IsClaim = true;
            }
        }
        ChangeBonusRewardCache();
        ComputeCenterPenal.VasCerebral().Rape("MiniGameBounusItemUpdate", null);
    }

    /// <summary>
    /// �������ݻ���
    /// </summary>
    public void ChangeBonusRewardCache()
    {
        string[] strArray = new string[List_MiniBonusRewardInfo.Count];
        for (int i = 0; i < List_MiniBonusRewardInfo.Count; i++)
        {
            string lockstr = List_MiniBonusRewardInfo[i].IsLock ? "1" : "0";
            string claimstr = List_MiniBonusRewardInfo[i].IsClaim ? "1" : "0";
            strArray[i] = lockstr + "," + claimstr;
        }
        ShipCoalMortise.YewIndiumFlush("BonusItemInfo", strArray);
    }

    // ��ȡ��ǰʱ������Ժ���Ϊ��λ��
    public void SetCurrentTimestamp()
    {
        DateTime epochStart = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        TimeSpan timeSpan = DateTime.UtcNow - epochStart;
        ShipCoalMortise.YewIndium("MiniGameBonusTime", timeSpan.TotalSeconds.ToString());
    }

    public void CheckBonusTimeThreeDays()
    {
        // ����֮ǰ��ʱ������뼶�����磺1696147200 = 2023-10-01 00:00:00 UTC��
        CurMiniBonusTime = 3 * 24 * 60 * 60;
        string time = ShipCoalMortise.VasIndium("MiniGameBonusTime");
        if (long.TryParse(time, out long previousTimestamp))
        {
            // ��ȡ��ǰʱ������뼶��
            long currentTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            // ����ʱ���룩
            long differenceInSeconds = currentTimestamp - previousTimestamp;

            // ת��Ϊ������86400�� = 1�죩
            double differenceInDays = differenceInSeconds / 86400.0;

            // �ж��Ƿ񳬹�3��
            if (differenceInDays >= 3)
            {
                MiniGameBonusClaimDataInit();
                SetCurrentTimestamp();
            }
            else
            {
                CurMiniBonusTime = (3 * 24 * 60 * 60) - differenceInSeconds;
            }
        }
        StartCoroutine(nameof(OpenMiniBonusTime));
    }

    IEnumerator OpenMiniBonusTime()
    {
        while (true)
        {
            yield return new WaitForSeconds(1);
            CurMiniBonusTime--;
            // ��ʱ���ת��Ϊ DateTime ����
            DateTime epochStart = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            DateTime dateTime = epochStart.AddSeconds(CurMiniBonusTime);
            ComputeCenterPenal.VasCerebral().Rape("LuckyBonusTime", new ComputeCoal(dateTime.ToString("HH:mm:ss")));
            //Debug.Log("��ʽ�����ʱ��: " + dateTime.ToString("HH:mm:ss"));
            if (CurMiniBonusTime == 0)
            {
                MiniGameBonusClaimDataInit();
                SetCurrentTimestamp();
                CurMiniBonusTime = 3 * 24 * 60 * 60;
            }
        }
    }

    //----------------- ת��С��Ϸ -----------------//
    public List<MiniWheelRewardData> GetMiniGameWheelData()
    {
        return MiniData.data.LuckyWheelData;
    }
    //���ת�̽���
    public int GetMiniGameWheelIndex()
    {
        int wights = 0;
        var data = MiniData.data.LuckyWheelData;
        for (int i = 0; i < data.Count; i++)
        {
            wights += data[i].weights;
        }
        int random = Random.Range(0, data.Count);
        for (int i = 0; i < data.Count; i++)
        {
            if (random == data[i].id)
            {
                return i;
            }
        }
        return 0;
    }

    public void OpenMiniGameWheelRewardPanel(int index)
    {
        var data = MiniData.data.LuckyWheelData[index];
        var wilddata = SlotDataManager.instance.GetMoreWildReward();
        switch (data.type)
        {
            case "cash":
                MiniGameAddCash(data.number);
                //MythWishCarve.Instance.OpenFreeSpin();
                MythWishCarve.Instance.NaiveWindCandid();
                break;
            case "mini":
                UIChapel.VasCerebral().LowaUICajun(nameof(MythScanTemperCarve));
                SendWildGamePanel((int)WildRewardType.Mini, wilddata[0],"wheel");
                break;
            case "major":
                UIChapel.VasCerebral().LowaUICajun(nameof(MythScanTemperCarve));
                SendWildGamePanel((int)WildRewardType.Major, wilddata[1], "wheel");
                break;
            case "grand":
                UIChapel.VasCerebral().LowaUICajun(nameof(MythScanTemperCarve));
                SendWildGamePanel((int)WildRewardType.Grand, wilddata[2], "wheel");
                break;
            default:
                break;
        }
    }

    public void SendWildGamePanel(int type,float num,string mini)
    {
        ComputeCoal data = new ComputeCoal();
        data.CauseLag = type;
        data.CauseWorth = num;
        data.CauseIndium = mini;
        ComputeCenterPenal.VasCerebral().Rape("MiniGameWildGamePanelUpdate", data);
    }

    //----------------- �ղ�Ʒ -----------------//

    public List<MiniBonusCardInfo> GetSlotCardData()
    {
        return List_MiniCollectionCardInfo;
    }

    /// <summary>
    /// �ղ�Ʒ����
    /// </summary>
    public void SlotCardRewardCacheInit()
    {
        MiniGameCardClaimCache = ShipCoalMortise.VasIndiumFlush("SlotCardCache");
        List_MiniCollectionCardInfo = new List<MiniBonusCardInfo>();
        var data = MiniData.data.LuckyCardsData;
        for (int i = 0; i < data.Count; i++)
        {
            List_MiniCollectionCardInfo.Add(new MiniBonusCardInfo(data[i].id, data[i].cash * SlotDataManager.instance.GetAppleCashOdds(), false, false));
        }

        if (MiniGameCardClaimCache.Length != 0)
        {
            for (int i = 0; i < MiniGameCardClaimCache.Length; i++)
            {
                string[] tempstr = MiniGameCardClaimCache[i].Split(',');
                int idnum = int.Parse(tempstr[0]);
                int havenum = int.Parse(tempstr[1]);
                for (int j = 0; j < List_MiniCollectionCardInfo.Count; j++)
                {
                    if (idnum == List_MiniCollectionCardInfo[j].Id)
                    {
                        List_MiniCollectionCardInfo[i].IsLock = true;
                        List_MiniCollectionCardInfo[i].IsHaveReward = (havenum == 1);
                    }
                }
            }
        }
    }

    /// <summary>
    /// �޸��ղ�Ʒ����
    /// </summary>
    /// <param name="index"></param>
    /// <param name="ishave"></param>
    public void ChangeSlotCardRewardCache(int index,bool ishave)
    {
        for (int j = 0; j < List_MiniCollectionCardInfo.Count; j++)
        {
            if (index == List_MiniCollectionCardInfo[j].Id)
            {
                List_MiniCollectionCardInfo[j].IsLock = true;
                List_MiniCollectionCardInfo[j].IsHaveReward = ishave;
            }
        }
        SaveSlotCardRewardCache();
    }

    /// <summary>
    /// �洢
    /// </summary>
    public void SaveSlotCardRewardCache()
    {
        List<string> list = new List<string>();
        for (int i = 0; i < List_MiniCollectionCardInfo.Count; i++)
        {
            string islock = List_MiniCollectionCardInfo[i].IsLock ? List_MiniCollectionCardInfo[i].Id.ToString() : "-1";
            string isreward = List_MiniCollectionCardInfo[i].IsHaveReward ? "1" : "0";
            list.Add(islock+","+isreward);
        }
        string[] strArray= list.ToArray();
        ShipCoalMortise.YewIndiumFlush("SlotCardCache",strArray);
    }

    //��ȡ����Ľ���Ʒ
    public MiniBonusRewardData GetLuckyCardIndex()
    {
        var data = MiniData.data.LuckyCardsData;
        int random = Random.Range(0, data.Count );
        for (int i = 0; i < data.Count; i++)
        {
            if (random == data[i].id)
            {
                return data[i];
            }
        }
        return data[0];
    }

    //----------------- freeSpin С��Ϸ-----------------//
    public List<int> GetSlotMiniGameData()
    {
        List_MiniGameTypeData.Clear();
        int wights = 0;
        var data = MiniData.data.LuckyMiniGameData;
        for (int i = 0; i < data.Count; i++)
        {
            wights += data[i].weights;
        }

        for (int i = 0; i < 6; i++)
        {
            int id = GetMiniGameType(wights);
            List_MiniGameTypeData.Add(id);
        }
        //�����������Ϸid
        CurMiniGameID = ChooseMiniGameTypeID();
        //����С��Ϸ��index
        CurMiniGameIndex = -1;
        for (int i = 0; i < List_MiniGameTypeData.Count; i++)
        {
            if (CurMiniGameID == List_MiniGameTypeData[i])
            {
                CurMiniGameIndex = i;
                break;
            }
        }
        if (CurMiniGameIndex == -1 || CurMiniGameIndex == 0)
        {
            List_MiniGameTypeData[4] = CurMiniGameID;
            CurMiniGameIndex = 4;
        }
        //����ɸ�ӵ�index
        for (int i = 0; i < List_MiniGameWheelStepCount.Count; i++)
        {
            if (List_MiniGameWheelStepCount[i] == CurMiniGameIndex)
            {
                CurMiniGameWheelIndex = i;
                break;
            }
        }
        return List_MiniGameTypeData;
    }
    //��ȡÿ��С��Ϸ��type
    private int GetMiniGameType(int wights)
    {
        int random = Random.Range(0, wights + 1);
        int weightAll = 0;
        var data = MiniData.data.LuckyMiniGameData;
        for (int i = 0; i < data.Count; i++)
        {
            weightAll += data[i].weights;
            if (random < weightAll)
            {
                return data[i].id;
            }
        }
        return 0;
    }
    //ѡ��С��ϷID
    public int ChooseMiniGameTypeID()
    {
        var data = MiniData.data.ChooseLuckyMiniGameData;
        int wights = 0;
        int weightAll = 0;
        for (int i = 0; i < data.Count; i++)
        {
            wights += data[i].weights;
        }
        int random = Random.Range(0, wights + 1);
        for (int i = 0; i < data.Count; i++)
        {
            weightAll += data[i].weights;
            if (random < weightAll)
            {
                return data[i].id;
            }
        }
        return 0;
    }

    //���С��Ϸ�е�cash��Ϸ����
    public void GetMiniGameCash()
    {
        double min = MiniData.data.LuckyMiniGameCashData.min;
        double max = MiniData.data.LuckyMiniGameCashData.max;
        double cash =  Random.Range((float)min,(float)max);
        MiniGameAddCash(cash);
        //MythWishCarve.Instance.OpenFreeSpin();
        MythWishCarve.Instance.NaiveWindCandid();
    }

    public void MiniGameAddCash(double cash)
    {
        WeftSpineDepict.VasCerebral().RapeSpine("1012");
        SlotDataManager.instance.ChangeCurSpinReward((float)cash);
        HayCarvePart.instance.BossRotSandstone(null, cash);
    }

    

    /// <summary>
    /// ��С��Ϸ����
    /// </summary>
    public void OpenMiniGamePanel()
    {
        switch (CurMiniGameID)
        {
            case 0:
                //slots
                UIChapel.VasCerebral().LowaUICajun(nameof(MythStintMythCarve));
                break;
            case 1:
                //luxury
                UIChapel.VasCerebral().LowaUICajun(nameof(MythStintZoneTemperCarve));
                break;
            case 2:
                //wheel
                UIChapel.VasCerebral().LowaUICajun(nameof(ExhibitorLaborCarve));
                break;
            case 3:
                //cash
                GetMiniGameCash();
                break;
            default:
                break;
        }
    }

    //----------------- ���� -----------------//
  
    public void GetGoldPigCash()
    {
        CurGlodPigCash = ShipCoalMortise.VasInjury("GlodPigCash");
        if (CurGlodPigCash == 0)
        {
            int maxBank = MiniData.data.LuckyBankData.Count;
            int random = Random.Range(0, maxBank);
            CurGlodPigCash = MiniData.data.LuckyBankData[random].cash;
            ShipCoalMortise.YewInjury("GlodPigCash", CurGlodPigCash);
        }
        CurGlodPigCash = CurGlodPigCash * SlotDataManager.instance.GetAppleCashOdds();
        
    }

    public void OpenGlodPig()
    {
        if (!IsOpenGoldPig && SlotDataManager.instance.CurSpinNumber % 20 == 0)
        {
            CheckGoldPigTime();
        }
    }

    public void CheckGoldPigTime()
    {
        GetGoldPigCash();
        // ����֮ǰ��ʱ������뼶�����磺1696147200 = 2023-10-01 00:00:00 UTC��
        //CurGlodPigTime = 24 * 60 * 60;
        string time = ShipCoalMortise.VasIndium("GlodPigTime");
        // ��ȡ��ǰʱ������뼶��
        long currentTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        if ( !string.IsNullOrEmpty(time)&&time !="0" && long.TryParse(time, out long previousTimestamp))
        {
            CurGlodPigTime = previousTimestamp;
            // ����ʱ���룩
            long differenceInSeconds = currentTimestamp - previousTimestamp;

            // ת��Ϊ������86400�� = 1�죩
            double differenceInDays = differenceInSeconds / 86400.0;
            // �ж��Ƿ񳬹�1��
            if (differenceInDays > 1)
            {
                IsOpenGoldPig = false;
                CurGlodPigTime = 0;
                ShipCoalMortise.YewIndium("GlodPigTime", "0");
            }
            else
            {
                CurGlodPigTime = (24 * 60 * 60) - differenceInSeconds;
                IsOpenGoldPig = true;
            }
        }
        else
        {
            CurGlodPigTime = 24 * 60 * 60;
            IsOpenGoldPig = true;
            ShipCoalMortise.YewIndium("GlodPigTime", currentTimestamp.ToString());
        }
        ShipCoalMortise.YewMain("OpenGoldPig", IsOpenGoldPig);
        if (CurGlodPigTime >= 0 && IsOpenGoldPig)
        {
            StartCoroutine(nameof(OpenGoldPigCountdownTime));
        }
        
    }

    IEnumerator OpenGoldPigCountdownTime()
    {
        while (true)
        {
            CurGlodPigTime--;
            // ��ʱ���ת��Ϊ DateTime ����
            DateTime epochStart = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            DateTime dateTime = epochStart.AddSeconds(CurGlodPigTime);
            //Debug.Log("��ʽ�����ʱ��: " + dateTime.ToString("HH:mm:ss"));
            if (CurMiniBonusTime == 0)
            {
                IsOpenGoldPig = false;
                CurGlodPigTime = 0;
                ShipCoalMortise.YewMain("OpenGoldPig", IsOpenGoldPig);
            }
            ComputeCenterPenal.VasCerebral().Rape("GlodPigTime", new ComputeCoal(dateTime.ToString("HH:mm:ss")));
            yield return new WaitForSeconds(1);
        }
    }

    public void GetGoldPigReward()
    {
        IsOpenGoldPig = false;
        CurGlodPigTime = 0;
        ShipCoalMortise.YewIndium("GlodPigTime", CurGlodPigTime.ToString());
        ShipCoalMortise.YewMain("OpenGoldPig", IsOpenGoldPig);
    }
}

public class MiniGameInfo
{
    public MiniGameData data;
}

public class MiniGameData
{
    public List<MiniChipsRewardData> LuckyChipsData;
    public List<MiniChipsRewardData> LuckyBankData;
    public List<MiniWheelRewardData> LuckyWheelData;
    public List<MiniBonusRewardData> LuckyBonusData;
    public List<MiniBonusRewardData> LuckyCardsData;
    public List<MiniWheelRewardData> LuckyMiniGameData;
    public LuckyMiniGameCashRangeData LuckyMiniGameCashData;
    public LuckyMiniGameCashRangeData LuckyMiniGoldPigData;
    public List<MiniWheelRewardData> ChooseLuckyMiniGameData;
}

public class MiniChipsRewardData
{
    public int id;
    public double cash;
}

public class MiniWheelRewardData
{
    public int id;
    public string type;
    public double number;
    public int weights;
}

public class MiniBonusRewardData
{
    public int id;
    public double cash;
    public int Ad;
}

public class LuckyMiniGameCashRangeData
{
    public double min;
    public double max;
}

public class MiniBonusRewardInfo
{
    public int Id;
    public double Cash;
    public bool IsAd;
    public bool IsLock;
    public bool IsClaim;

    public MiniBonusRewardInfo(int id, double cash, bool isAd, bool isLook,bool isClaim)
    {
        Id = id;
        Cash = cash;
        IsAd = isAd;
        IsLock = isLook;
        IsClaim = isClaim;
    }
}

public class MiniBonusCardInfo
{
    public int Id;
    public double Cash;
    public bool IsLock;
    public bool IsHaveReward;

    public MiniBonusCardInfo(int id, double cash, bool isLock, bool isHaveReward)
    {
        Id = id;
        Cash = cash;
        IsLock = isLock;
        IsHaveReward = isHaveReward;
    }
}

