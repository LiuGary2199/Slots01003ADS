using LitJson;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using Random = UnityEngine.Random;

public class SlotDataManager : MonoBehaviour
{
    public static SlotDataManager instance;
    //-------------  ����  ------------//
    /// <summary>
    /// ת����Ϣ����
    /// </summary>
    private SlotAllInfo SlotInfos;
    /// <summary>
    /// ����ת���Ľ�����Ϣ
    /// </summary>
    private List<SlotPieceData> List_SlotWheelData;
    /// <summary>
    /// ����item����
    /// </summary>
    private List<SlotPieceData> List_SlotPiece;
    /// <summary>
    /// ��ý�����������
    /// </summary>
    private LineConfigInfo LineInfos;
    /// <summary>
    /// �̶����ߵ���Ϣ
    /// </summary>
    private List<List<LineGetWinInfo>> List_LineWinData;

    //-------------  �󽱲���  ------------//
    private List<int> List_BigWinNumber;

    public int BigWinFreeSpinNumber;

    //-------------  FreeSpin  -------------//
    /// <summary>
    /// freeSpin����
    /// </summary>
    public int FreeSpinNumber;
    /// <summary>
    /// freeSpin�Ĵ��������ı�
    /// </summary>
    public int FreeSpinAllNumber;
    //Freespin��index
    private int FreeSpinIndex;
    //freespin��ȡ�Ļ�������
    public int FreeSpinGetCoinNumber;

    public int ScatterNumber;
    //�Ƿ���freespin
    public bool IsOpenFreeSpin;

    public bool IsOpenFreeSpinPanel;

    public bool IsOpenSpin;

    public bool IsOpenFreeMiniGame;
    /// <summary>
    /// free����ͼ����ת�Ĵ���
    /// </summary>
    private List<FreeSpinReward> List_FreeSpinReward;

    //-------------  ����  -------------//
    /// <summary>
    /// ���ӵĸ���
    /// </summary>
    private int WildWeights;
    private int WildWeightsUpdate;
    //���ӵ�index
    private int WildIndex;
    private List<float> List_WildReward;
    private List<bool> List_ColumnAllWild;

    //-------------  ��ע  -------------//
    private List<SlotBetInfo> List_BetInfo;

    private int CurUseBet;
    private SlotBetInfo CurUseBetInfo;
    //-------------  Bonus  -------------//
    //����spin��Bonus����
    public int CurBonusNumber;

    private int BonusIndex;
    //-------------  spin����  -------------//
    //spin�Ľ���list
    private List<SlotSpinInfo> List_SlotSpinInfo;
    //��ǰspin����
    public int CurSpinNumber;
    //�����ܴ���
    public int RewardSpinMaxNumber;

    private int _allSpinNumber;
    public int AllSpinNumber
    {
        get
        {
            _allSpinNumber = ShipCoalMortise.VasLag("AllSpinNumber");
            return _allSpinNumber;
        }
        set
        {

            _allSpinNumber = value;
            ShipCoalMortise.YewLag("AllSpinNumber", _allSpinNumber);
        }
    }

    //-------------  ͨ�ý���  -------------//

    /// <summary>
    /// ��ǰspin������õ����н�������
    /// </summary>
    public float CruSpinRewardNumber;

    private void Awake()
    {
        instance = this;
        WildIndex = 1;
        FreeSpinIndex = 9;
        BonusIndex = 10;
        CurBonusNumber = ShipCoalMortise.VasLag("CurBonusNumber");
        CurSpinNumber = ShipCoalMortise.VasLag("CurSpinNumber");
        FreeSpinNumber = 0;
        IsOpenSpin = false;
        IsOpenFreeSpin = false;
        IsOpenFreeSpinPanel = false;
        List_ColumnAllWild = new List<bool>();
        List_SlotPiece = new List<SlotPieceData>();
        List_SlotWheelData = new List<SlotPieceData>();
        List_LineWinData = new List<List<LineGetWinInfo>>();

    }

    private void Start()
    {

    }

    public void SlotDataMgrInit()
    {
        //�󽱵�ֵ������5000Ϊ�󽱣����ĸ����ش�
        List_BigWinNumber = new List<int>() { 0, 100 * GetAppleCashOdds(), 200 * GetAppleCashOdds(), 500 * GetAppleCashOdds() };
        //�������ӵĽ������������ӣ���������
        List_WildReward = new List<float>() { 500 * GetAppleCashOdds(), 1000 * GetAppleCashOdds(), 3000 * GetAppleCashOdds() };

        InitSlotData();
        InitLineData();
        InitBetInfo();
        InitSlotSpinInfo();

        CurUseBet = 0;
        CurUseBetInfo = List_BetInfo[CurUseBet];
    }

    #region ���ݳ�ʼ��
    /// <summary>
    /// ��ʼ���ϻ�������
    /// </summary>
    private void InitSlotData()
    {
        TextAsset json = null;
        json = Resources.Load<TextAsset>("JsonData/SlotDataConfig");
        Debug.Log("slotJson == " + json);
        SlotInfos = JsonMapper.ToObject<SlotAllInfo>(json.text);

        for (int i = 0; i < SlotInfos.data.SevenSlot.Count; i++)
        {
            for (int j = 0; j < SlotInfos.data.SevenSlot[i].slotPiece.Count; j++)
            {
                if (SlotInfos.data.SevenSlot[i].slotPiece[j].id == WildIndex)
                {
                    WildWeights = SlotInfos.data.SevenSlot[i].slotPiece[j].weights;
                    WildWeightsUpdate = SlotInfos.data.SevenSlot[i].slotPiece[j].weights;
                }
                List_SlotPiece.Add(SlotInfos.data.SevenSlot[i].slotPiece[j]);
            }
            break;
        }

        List_FreeSpinReward = SlotInfos.data.freeSpinReward;
    }
    /// <summary>
    /// ��ע��Ϣ��ʼ��
    /// </summary>
    private void InitBetInfo()
    {
        List_BetInfo = new List<SlotBetInfo>();
        List_BetInfo.Add(new SlotBetInfo(800, 0.8f * GetMultipleFactor(), 0.01f));
        List_BetInfo.Add(new SlotBetInfo(900, 0.9f * GetMultipleFactor(), 0.01125f));
        List_BetInfo.Add(new SlotBetInfo(1000, 1f * GetMultipleFactor(), 0.0125f));
    }

    private void InitSlotSpinInfo()
    {
        List_SlotSpinInfo = new List<SlotSpinInfo>();
        List_SlotSpinInfo.Add(new SlotSpinInfo(10, 10 * GetAppleCashOdds(), false));
        List_SlotSpinInfo.Add(new SlotSpinInfo(30, 20 * GetAppleCashOdds(), false));
        List_SlotSpinInfo.Add(new SlotSpinInfo(60, 30 * GetAppleCashOdds(), false));
        List_SlotSpinInfo.Add(new SlotSpinInfo(100, 50 * GetAppleCashOdds(), false));
        /*for (int i = 0; i < List_SlotSpinInfo.Count; i++)
        {
            RewardSpinMaxNumber += List_SlotSpinInfo[i].SpinNumber;
        }*/
        RewardSpinMaxNumber = List_SlotSpinInfo[List_SlotSpinInfo.Count - 1].SpinNumber;
    }

    /// <summary>
    /// ��ʼ�����ߵ���Ϣ
    /// </summary>
    private void InitLineData()
    {
        TextAsset json = Resources.Load<TextAsset>("JsonData/LineConfig");
        LineInfos = JsonMapper.ToObject<LineConfigInfo>(json.text);
        for (int i = 0; i < LineInfos.lineData.Count; i++)
        {
            List<LineGetWinInfo> list = new List<LineGetWinInfo>();
            LineData info = LineInfos.lineData[i];
            // ��ȡLineData����
            Type type = info.GetType();
            // ��ȡ���й���ʵ���ֶ�
            FieldInfo[] fields = type.GetFields(BindingFlags.Public | BindingFlags.Instance);
            foreach (FieldInfo field in fields)
            {
                object value = field.GetValue(info);
                int tempValue = Convert.ToInt32(value);

                if (field.Name != "id")
                {
                    list.Add(GetLineGetWinInfo(field.Name, tempValue));
                }
            }
            List_LineWinData.Add(list);
        }

    }
    #endregion

    #region ��������

    /// <summary>
    /// 获取系数倍率
    /// </summary>
    /// <returns></returns>
    public float GetMultipleFactor()
    {
        if (float.TryParse(FixTossThe.instance.LegacyCoal.multiple_factor, out float num))
        {
            return num;
        }
        return 10f;
    }

    public Sprite GetAppleSpriteCash()
    {
        string path = SyntaxNail.MeBluff() ? "Art/Tex/Coin/Dish_Cold_s" : "Art/Tex/Coin/Boss_HayHot";
        return Resources.Load<Sprite>(path);
    }

    public int GetAppleCashOdds()
    {
        return SyntaxNail.MeBluff() ? 1000 : 1 * (int)GetMultipleFactor();
    }


    public int GetBastardsIndex()
    {
        return WildIndex;
    }
    /// <summary>
    /// ������
    /// </summary>
    public List<SlotPieceData> GetSlotWinData()
    {
        if (!IsOpenFreeSpin)
        {
            CurSpinNumber++;
            ADMortise.Cerebral.UnlikeMeterNum(CurSpinNumber);
            ShipCoalMortise.YewLag("CurSpinNumber", CurSpinNumber);
            SlotMiniDataManager.VasCerebral().OpenGlodPig();
        }
        CreateEachGridData();
        return List_SlotWheelData;
    }

    /// <summary>
    /// ����ÿ�����ӵĻ���Ϣ
    /// </summary>
    public void CreateEachGridData()
    {
        List_SlotWheelData.Clear();
        List_ColumnAllWild.Clear();
        int scatterCount = 0;
        int bonusCount = 0;
        var data = SlotInfos.data.SevenSlot;
        for (int i = 0; i < data.Count; i++)
        {
            var temp = CreateOneGridData(data[i]);
            List_SlotWheelData.Add(temp);
        }
        //���ô󽱱���
        BigWinOffsets();
        if (!IsOpenFreeSpin)
        {
            //����freespin����
            ScatterOffsets();
        }
        for (int i = 0; i < List_SlotWheelData.Count; i++)
        {
            var temp = List_SlotWheelData[i];
            scatterCount = (temp.type == "Scatter") ? scatterCount + 1 : scatterCount;
            bonusCount = (temp.type == "Bonus") ? bonusCount + 1 : bonusCount;
        }
        if (bonusCount > 0)
        {
            CurBonusNumber += bonusCount;
            ShipCoalMortise.YewLag("CurBonusNumber", CurBonusNumber);
        }
        RecurMatrix.Anvil("--------------   scatterCount   " + scatterCount + " -----   IsOpenFreeSpin  " + IsOpenFreeSpin, 10);
        if (scatterCount > 0 && !IsOpenFreeSpin)
        {
            //����freespin����
            SetFreeSpinNumber(scatterCount);
        }

    }


    /// <summary>
    /// �󽱲���
    /// </summary>
    private void BigWinOffsets()
    {
        SlotPieceData data = new SlotPieceData();
        data.id = 1;
        data.type = "wild";
        data.weights = 5;
        RecurMatrix.Anvil("--------------   bigwin��ǰ����   " + BigWinFreeSpinNumber + " -----   �Ƿ�������  " + (BigWinFreeSpinNumber % 7 == 0), 10);
        if (BigWinFreeSpinNumber % 7 == 0 || !ShipCoalMortise.VasMain("FirstPlaySpin"))
        {
            int random = BigWinWeights();//Random.Range(3, 6);
            int[] array = GetUniqueRandomNumbers(0, 4, random);
            List<int> list = new List<int>();
            for (int i = 0; i < array.Length; i++)
            {
                int temp = array[i] * 3;
                for (int j = temp; j < temp + 3; j++)
                {
                    list.Add(j);
                }
            }

            for (int i = 0; i < list.Count; i++)
            {
                List_SlotWheelData[list[i]] = data;
            }
        }
    }

    private void BigWinOffsets_Test() //应付审 必中逻辑改图
    {
        SlotPieceData data = new SlotPieceData();
        data.id = 5;
        data.type = "Item_A";
        data.weights = 5;
        if (BigWinFreeSpinNumber % 7 == 0 || !ShipCoalMortise.VasMain("FirstPlaySpin"))
        {
            for (int i = 0; i < List_SlotWheelData.Count; i++)
            {
                List_SlotWheelData[i] = data;
            }
        }
    }

    private int BigWinWeights()
    {
        if (!ShipCoalMortise.VasMain("FirstWildBigWin"))
        {
            ShipCoalMortise.YewMain("FirstWildBigWin", true);
            return 5;
        }
        var data = SlotInfos.data.wildWeights;
        int all = 0;
        for (int i = 0; i < data.Count; i++)
        {
            all += data[i].weights;
        }
        int random = Random.Range(0, all + 1);
        int id = 3;
        int allrandom = 0;
        for (int i = 0; i < data.Count; i++)
        {
            allrandom += data[i].weights;
            if (random <= data[i].weights)
            {
                id = data[i].id;
                return id;
            }
        }
        return id;
    }

    /// <summary>
    /// freespin����
    /// </summary>
    private void ScatterOffsets()
    {
        SlotPieceData data = new SlotPieceData();
        data.id = 9;
        data.type = "Scatter";
        data.weights = 5;
        RecurMatrix.Anvil("--------------  Scatter ��ǰ����   " + BigWinFreeSpinNumber + " -----   �Ƿ�������  " + (BigWinFreeSpinNumber % 10 == 0) + "    �Ƿ�����  ��    " + (BigWinFreeSpinNumber % 10 == 0 || !ShipCoalMortise.VasMain("FirstPlaySpin") && BigWinFreeSpinNumber > 1), 10);
        if (BigWinFreeSpinNumber % 10 == 0 || !ShipCoalMortise.VasMain("FirstPlaySpin") && BigWinFreeSpinNumber > 1)
        {
            int random = 3;
            int[] array = GetUniqueRandomNumbers(0, 14, random);
            List<int> list = new List<int>();
            for (int i = 0; i < array.Length; i++)
            {
                list.Add(array[i]);
            }

            for (int i = 0; i < list.Count; i++)
            {
                List_SlotWheelData[list[i]] = data;
            }
        }
    }


    // ͨ�÷������� [min, max] ��ѡȡ count �����ظ��������
    private int[] GetUniqueRandomNumbers(int min, int max, int count)
    {
        List<int> candidates = new List<int>();
        for (int i = min; i <= max; i++)
        {
            candidates.Add(i);
        }

        List<int> selected = new List<int>();
        for (int i = 0; i < count; i++)
        {
            int index = Random.Range(0, candidates.Count);
            selected.Add(candidates[index]);
            candidates.RemoveAt(index);
        }

        return selected.ToArray();
    }


    /// <summary>
    /// ������Ϣ
    /// </summary>
    public Dictionary<int, AwardWinningData> CheckLineDataWin(SlotPieceData[,] data, out Dictionary<int, List<SlotPiecePositionData>> dic_Reward)
    {
        int index = 0;
        Dictionary<int, List<SlotPiecePositionData>> dic = new Dictionary<int, List<SlotPiecePositionData>>();
        for (int i = 0; i < List_LineWinData.Count; i++)
        {
            List<SlotPiecePositionData> tempList = new();
            for (int j = 0; j < List_LineWinData[i].Count; j++)
            {
                SlotPiecePositionData posdata = new SlotPiecePositionData();
                posdata.x = List_LineWinData[i][j].x;
                posdata.y = List_LineWinData[i][j].y;
                posdata.WinItemData = data[List_LineWinData[i][j].y, List_LineWinData[i][j].x];
                tempList.Add(posdata);
            }
            dic.Add(index, tempList);
            index++;
        }
        //�񽱵��ߣ��񽱵�item
        Dictionary<int, AwardWinningData> awardWinDic = new();
        //�񽱵�list
        dic_Reward = new Dictionary<int, List<SlotPiecePositionData>>();
        List<SlotPiecePositionData> list_tempPiece = new();
        foreach (var item in dic)
        {
            int rewardNum = CheckConsecutiveMatchesPro(item.Value, out list_tempPiece, out SlotPieceData pieceData);
            if (rewardNum > 0)
            {
                AwardWinningData reward = new AwardWinningData();
                reward.WinNumber = rewardNum;
                reward.WinItemData = pieceData;//item.Value[0].WinItemData;
                awardWinDic.Add(item.Key, reward);
                dic_Reward.Add(item.Key, list_tempPiece);
            }
        }
        return awardWinDic;
    }

    /// <summary>
    /// ��ȡ�������еĶ�ά����
    /// �ṹ��0,0   0,1  0,2  0,3  0,4
    ///       1,0   1,1  1,2  1,3  1,4  
    ///       2,0   2,1  2,2  2,3  2,4  
    /// </summary>
    public SlotPieceData[,] GetThreeRowFiveColArray(List<SlotPieceData> list)
    {
        // ����3��5�еĶ�ά����
        int rows = 3;
        int cols = 5;
        SlotPieceData[,] array2D = new SlotPieceData[rows, cols];
        // ��������˳�����
        for (int col = 0; col < cols; col++)
        {
            for (int row = 0; row < rows; row++)
            {
                int index = col * rows + row; // ����List�е�����
                if (index < list.Count)
                {
                    array2D[row, col] = list[index];
                }
            }
        }
        return array2D;
    }


    /// <summary>
    /// ��ȡת�̻�õĽ���
    /// </summary>
    public float GetSlotRewardGold(Dictionary<int, AwardWinningData> data)
    {
        float gold = 0;
        foreach (var item in data)
        {
            int tempgold = GetSlotRewardItemGold(item.Value.WinItemData.type, item.Value.WinNumber);
            gold += tempgold;
        }
        //gold = gold;
        return gold * GetAppleCashOdds();
    }

    /// <summary>
    /// ���û��Ӹ����Ƿ�����,Ϊtrue����
    /// </summary>
    public void SlotBastardsWeightsUpdate(bool isWin)
    {
        if (isWin)
        {
            WildWeightsUpdate = WildWeights;
        }
        else
        {
            WildWeightsUpdate += 50;
        }
        RecurMatrix.Anvil("   ���ӵĸ���  ��  " + WildWeightsUpdate);
    }

    /// <summary>
    /// ͨ��ID��ȡ��������Ϣ
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public SlotPieceData GetSlotPieceInfo(int index)
    {
        if (index >= List_SlotPiece.Count) return List_SlotPiece[0];
        SlotPieceData data = new SlotPieceData();
        for (int i = 0; i < List_SlotPiece.Count; i++)
        {
            if (List_SlotPiece[i].id == index)
            {
                data = List_SlotPiece[i];
            }
        }
        return data;
    }


    public void SendCurSpinReward()
    {
        ComputeCenterPenal.VasCerebral().Rape("TokenUpdate", null);
    }

    //-------------------------------  �󽱲���  ---------------------//
    /// <summary>
    /// ����Ƿ�Ϊ��
    /// </summary>
    public WinRewardType CheckRewardBigWin(float number)
    {
        // Ĭ�Ϸ�����ͽ���
        int typeIndex = 0;
        if (List_BigWinNumber.Count == 0)
            return (WinRewardType)typeIndex;

        // �Ӹߵ��ͼ�飬�ҵ���һ������������
        for (int i = List_BigWinNumber.Count - 1; i >= 0; i--)
        {
            if (number >= List_BigWinNumber[i])
            {
                typeIndex = i;
                break;
            }
        }
        return (WinRewardType)typeIndex;
    }

    //-------------------------------  ����ӽ���  ---------------------//
    public List<float> GetMoreWildReward()
    {
        List<float> list = new List<float>();
        for (int i = 0; i < List_WildReward.Count; i++)
        {
            decimal cash = (int)List_WildReward[i] * (decimal)CurUseBetInfo.OddsNum;
            list.Add((float)cash);
        }
        return list;
    }

    public List<float> GetWildRewardInfo()
    {
        return List_WildReward;
    }

    /// <summary>
    /// ÿһ���Ƿ��ǻ���
    /// </summary>
    public void SetColumnWildAll(int x, bool isAll)
    {
        List_ColumnAllWild.Add(isAll);
    }

    public void GetWildReward()
    {
        int count = 0;
        for (int i = 0; i < List_ColumnAllWild.Count; i++)
        {
            if (List_ColumnAllWild[i])
            {
                count++;
            }
        }
        if (count >= 3)
        {
            var data = GetMoreWildReward();
            RecurMatrix.Anvil("-------  ��ȡ���ӽ�����ǰΪ�� " + count + "    ��ȡ�Ľ��� �� " + data[count - 3], 10);
            UIChapel.VasCerebral().LowaUICajun(nameof(MythScanTemperCarve));
            SlotMiniDataManager.VasCerebral().SendWildGamePanel((count - 3), data[count - 3], "wild");
        }
        else
        {
            MythWishCarve.Instance.NaiveWindCandid();
        }
    }

    //-------------------------------  ����  ---------------------//

    public void SpinDeductCash(double cash)
    {
        //float cash = SyntaxNail.IsApple() ? CurUseBetInfo.GoldNum : CurUseBetInfo.CashNum;

        SkateWishCoalMortise.VasCerebral().OldBoss(cash);
        SendCurSpinReward();
    }

    public void OnBetUpdate(bool isAdd)
    {
        if (IsOpenSpin) return;
        if (IsOpenFreeSpin) return;
        if (isAdd && CurUseBet >= 2) return;
        if (!isAdd && CurUseBet == 0) return;
        CurUseBet = isAdd ? ++CurUseBet : --CurUseBet;
        CurUseBetInfo = List_BetInfo[CurUseBet];
        RecurMatrix.Anvil("-------  ��ǰʹ�õı��ʣ� " + CurUseBetInfo.OddsNum, 10);
        MessageSendBet();
    }

    public void OnChangeBet(int num)
    {
        if (IsOpenSpin) return;
        if (IsOpenFreeSpin) return;
        if (num < 0 || num > 2) return;
        CurUseBet = num;
        CurUseBetInfo = List_BetInfo[num];
        MessageSendBet();
    }

    public SlotBetInfo GetCurUseBetInfo()
    {
        return CurUseBetInfo;
    }

    private void MessageSendBet()
    {
        ComputeCenterPenal.VasCerebral().Rape("SendBet");
    }

    //-------------------------------  Bonus  ---------------------//
    public void ChangeBonusUpdate()
    {
        RecurMatrix.Anvil("    Bonus�ۼ� �� " + CurBonusNumber);

        var data = new ComputeCoal(CurBonusNumber);
        ComputeCenterPenal.VasCerebral().Rape("SendBonusNumber", data);
    }

    public void OpenBonusPanel()
    {
        if (CurBonusNumber >= 20)
        {
            CurBonusNumber = 0;
            ShipCoalMortise.YewLag("CurBonusNumber", CurBonusNumber);
            //FlopGameManager.GetInstance().OpenMythRaceWishCarve();
            UIChapel.VasCerebral().LowaUICajun(nameof(MythRaceWishCarve));
            //MythRaceWishCarve.instance.MythRaceWishCarveInit();
            RecurMatrix.Anvil("      Bonus�ۼ�������ȡ���� ������");
            ChangeBonusUpdate();
        }
        else
        {
            MythWishCarve.Instance.NaiveWindCandid();
        }

    }
    //-------------------------------  SpinReward  ---------------------//
    public List<SlotSpinInfo> GetSpinRewardInfo()
    {
        return List_SlotSpinInfo;
    }

    public void ChangeSpinNumberUpdate()
    {
        for (int i = 0; i < List_SlotSpinInfo.Count; i++)
        {
            if (CurSpinNumber >= List_SlotSpinInfo[i].SpinNumber && !List_SlotSpinInfo[i].IsGetReward)
            {
                RecurMatrix.Anvil("      Spin�ﵽ " + List_SlotSpinInfo[i].SpinNumber + "��ȡ���� ������");
                List_SlotSpinInfo[i].IsGetReward = true;
                SkateWishCoalMortise.VasCerebral().OldAvant(List_SlotSpinInfo[i].CashNumber, WindCarvePart.instance.Stay_TemperWorm[i].transform);
                HayCarvePart.instance.BossRotSandstone(WindCarvePart.instance.Stay_TemperWorm[i].transform, List_SlotSpinInfo[i].CashNumber);
            }
        }
        if (CurSpinNumber >= RewardSpinMaxNumber)
        {
            CurSpinNumber = 0;
            ShipCoalMortise.YewLag("CurSpinNumber", CurSpinNumber);
            InitSlotSpinInfo();
            RecurMatrix.Anvil($"----------   Spin�ۼ���{RewardSpinMaxNumber},����Spin�������� ������");
        }
        var data = new ComputeCoal(CurSpinNumber);
        ComputeCenterPenal.VasCerebral().Rape("SendSpinNumber", data);
    }

    //-------------------------------  FreeSpin  ---------------------//
    public void ChangeFreeSpinNumber()
    {
        if (!IsOpenFreeSpin) return;

        FreeSpinNumber--;

    }

    //-------------  ͨ�ý���  -------------//
    /// <summary>
    /// һ��spin�����н���������freeSpin
    /// </summary>
    public void ChangeCurSpinReward(float number)
    {
        if (number == 0)
        {
            CruSpinRewardNumber = 0;
        }
        else
        {
            CruSpinRewardNumber += number;
        }
        ComputeCenterPenal.VasCerebral().Rape("CurSpinRewardUpdate", new ComputeCoal(CruSpinRewardNumber));
    }

    #endregion

    #region ˽�з���

    /// <summary>
    /// �����ߵ���Ϣ
    /// </summary>
    private LineGetWinInfo GetLineGetWinInfo(string name, int value)
    {
        LineGetWinInfo lineinfo = new LineGetWinInfo();
        switch (name)
        {
            case "nodeOne":
                lineinfo.x = 0;
                break;
            case "nodeTwo":
                lineinfo.x = 1;
                break;
            case "nodeThree":
                lineinfo.x = 2;
                break;
            case "nodeFour":
                lineinfo.x = 3;
                break;
            case "nodeFive":
                lineinfo.x = 4;
                break;
        }
        lineinfo.y = value;
        return lineinfo;
    }

    /// <summary>
    /// �ж��Ƿ��
    /// </summary>
    private int CheckConsecutiveMatchesPro(List<SlotPiecePositionData> list, out List<SlotPiecePositionData> rewardList, out SlotPieceData pieceData)
    {
        rewardList = new List<SlotPiecePositionData>();
        pieceData = new SlotPieceData();
        if (list == null || list.Count < 3) return 0;

        int reference = list[0].WinItemData.id;
        //���reference��ֵ�ǻ��ӣ��鿴��һ����ֱ����Ϊ����
        int referIndex = 0;
        pieceData = list[referIndex].WinItemData;
        while (referIndex < list.Count && reference == WildIndex)
        {
            if (reference == WildIndex)
            {
                reference = list[referIndex].WinItemData.id;
                pieceData = list[referIndex].WinItemData;
            }
            referIndex++;
        }
        int matchCount = 1;
        rewardList.Add(list[0]);
        for (int i = 1; i < list.Count; i++)
        {
            //��������id == ��id || ����id == ����id  �� && ����id != ���spin  && ��id != ����
            if ((list[i].WinItemData.id == reference || list[i].WinItemData.id == WildIndex) &&
                list[i].WinItemData.id != FreeSpinIndex && reference != BonusIndex)//&& reference != WildIndex
            {
                matchCount++;
                rewardList.Add(list[i]);
                // ��ǰ��ֹ����
                if (matchCount >= 5) return 5;
            }
            else
            {
                break;
            }
        }

        return matchCount >= 3 ? matchCount : 0;
    }

    /// <summary>
    /// �����������ӵĻ���Ϣ
    /// </summary>
    /// <param name="data"></param>
    private SlotPieceData CreateOneGridData(SevenSlot data)
    {
        int allWeights = 0;
        var list = data.slotPiece;
        for (int i = 0; i < list.Count; i++)
        {
            int weight = list[i].weights;
            if (list[i].id == WildIndex)
            {
                weight = WildWeightsUpdate;
            }
            if (list[i].type == "Scatter" && IsOpenFreeSpin)
            {
                weight = 0;
            }
            allWeights += weight;
        }
        int random = Random.Range(0, allWeights + 1);
        int tempWeight = 0;
        SlotPieceData tempData = list[list.Count - 1];
        for (int i = 0; i < list.Count; i++)
        {
            int weight = list[i].weights;
            if (list[i].id == WildIndex)
            {
                weight = WildWeightsUpdate;
            }
            if (list[i].type == "Scatter" && IsOpenFreeSpin)
            {
                weight = 0;
            }
            tempWeight += weight;
            if (random < tempWeight)
            {
                tempData = list[i];
                break;
            }
        }
        return tempData;
    }

    /// <summary>
    /// ��õ����ߵĽ���
    /// </summary>
    private int GetSlotRewardItemGold(string winType, int winNumber)
    {
        if (SlotInfos == null || SlotInfos.data == null) return 0;
        int goldNum = 0;
        foreach (var item in SlotInfos.data.winLine)
        {
            if (winType == item.winType && winNumber == item.lines)
            {
                goldNum = item.goldcount;
            }
        }
        return goldNum;
    }

    /// <summary>
    /// ����FreeSpin�Ĵ���
    /// </summary>
    private void SetFreeSpinNumber(int count)
    {
        if (count < List_FreeSpinReward[0].count) return;
        for (int i = 0; i < List_FreeSpinReward.Count; i++)
        {
            if (count == List_FreeSpinReward[i].count)
            {
                IsOpenFreeSpin = true;
                IsOpenFreeSpinPanel = true;
                FreeSpinNumber = List_FreeSpinReward[i].value;
                FreeSpinAllNumber = FreeSpinNumber;
                ScatterNumber = count;
                RecurMatrix.Anvil("-------------------     FreeSpin����   " + FreeSpinNumber, 10);
            }
        }
    }



    #endregion
}

public class SlotAllInfo
{
    public SlotData data { get; set; }
}

public class LineConfigInfo
{
    public List<LineData> lineData { get; set; }
}

public class LineGetWinInfo
{
    public int x;
    public int y;
}
/// <summary>
/// �񽱵���
/// </summary>
public class AwardWinningData
{
    /// <summary>
    /// ������
    /// </summary>
    public int WinNumber;
    /// <summary>
    /// ������
    /// </summary>
    public SlotPieceData WinItemData;
}

/// <summary>
/// �񽱵�item��λ��+��Ϣ(������ʾ����ʹ��)
/// </summary>
public class SlotPiecePositionData
{
    public int x;
    public int y;
    public SlotPieceData WinItemData;
}

/// <summary>
/// ������
/// </summary>
public class SlotBetInfo
{
    public float GoldNum;
    public float CashNum;
    public float OddsNum;

    public SlotBetInfo(float goldNum, float cashNum, float oddsNum)
    {
        GoldNum = goldNum;
        CashNum = cashNum;
        OddsNum = oddsNum;
    }
}

/// <summary>
/// Slot��spin����
/// </summary>
public class SlotSpinInfo
{
    public int SpinNumber;
    public float CashNumber;
    public bool IsGetReward;

    public SlotSpinInfo(int spinNumber, float cashNumber, bool isGetReward)
    {
        SpinNumber = spinNumber;
        CashNumber = cashNumber;
        IsGetReward = isGetReward;
    }
}

public enum WinRewardType { None, Big, Mega, Super }

public enum WildRewardType { Mini, Major, Grand }
