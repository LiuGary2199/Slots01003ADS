using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class AGameManager : ASingletonBehaviour<AGameManager>
{

    #region 资源配置
    public GameObject GameRoot;
    public Sprite[] CardSprites;
    public Sprite[] CardSelectSprites;
    public Sprite[] OperatorSprites;
    #endregion

    #region 游戏
    private int CurrGold;

    public int AS_Level;
    public int Attack_Level;
    public int Size_Level;

    public List<int> UnlockSkinList;
    public int CurrentSkin;

    public AGameState GameState;

    private void Start()
    {
        Init();
    }

    public void Init()
    {
        ADebug.Log("游戏初始化");
        // A_AudioManager.Instance.PlayMusic("BGM");
        GameRoot.SetActive(true);
        ReadArchive();

        if (AGameModule.Base.IsDebugMode && Application.platform == RuntimePlatform.WindowsEditor)
        {
            AUIModule.Instance.ShowUI<ADebuggerPanel>();
        }

        GameState = AGameState.None;
        //打开主界面
        AUIModule.Instance.ShowUI<AGamePanel>();
        // A_AudioManager.Instance.PlayMusic("BGM");
    }

    public void ChangeGold(int gold)
    {
        CurrGold += gold;
        ADebug.Log($"ChangeGold: CurrGold:{CurrGold} {gold}");
        AEventModule.Send<int>(AEventType.ChangeGold, gold);
    }

    public Sprite GetCardCurrSkin()
    {
        return CardSprites[CurrentSkin];
    }

    public Sprite GetCardSelectCurrSkin()
    {
        return CardSelectSprites[CurrentSkin];
    }

    public void SetNumCurrColor(Text numTxt)
    {
        var outLine = numTxt.GetComponent<Outline>();
        outLine.enabled = false;
        Color color = default;
        switch (CurrentSkin)
        {
            case 0:
                ColorUtility.TryParseHtmlString("#FF7E00", out color);
                break;
            case 1:
                ColorUtility.TryParseHtmlString("#03488E", out color);
                break;
            case 2:
                ColorUtility.TryParseHtmlString("#B76815", out color);
                break;
            case 3:
                ColorUtility.TryParseHtmlString("#3E1A03", out color);
                break;
            case 4:
                ColorUtility.TryParseHtmlString("#AF3916", out color);
                break;
        }

        numTxt.color = color;
    }

    public void SetNumSelectCurrColor(Text numTxt)
    {
        Color color = default;
        Color outlineColor = default;
        var outLine = numTxt.GetComponent<Outline>();
        switch (CurrentSkin)
        {
            case 0:
                outLine.enabled = false;
                ColorUtility.TryParseHtmlString("#FF6000", out color);
                break;
            case 1:
                outLine.enabled = true;
                ColorUtility.TryParseHtmlString("#0087DD", out outlineColor);
                ColorUtility.TryParseHtmlString("#FFFFFF", out color);
                break;
            case 2:
                outLine.enabled = true;
                ColorUtility.TryParseHtmlString("#915B3C", out outlineColor);
                ColorUtility.TryParseHtmlString("#FFFFFF", out color);
                break;
            case 3:
                outLine.enabled = true;
                ColorUtility.TryParseHtmlString("#833E07", out outlineColor);
                ColorUtility.TryParseHtmlString("#FFFFFF", out color);
                break;
            case 4:
                outLine.enabled = true;
                ColorUtility.TryParseHtmlString("#EC5F64", out outlineColor);
                ColorUtility.TryParseHtmlString("#FFFFFF", out color);
                break;
        }
        outLine.effectColor = outlineColor;
        numTxt.color = color;
    }

    public int GetCurrGold()
    {
        return CurrGold;
    }

    void OnApplicationQuit()
    {
        SaveArchive();
    }
    #endregion


    #region 存档
    public void ReadArchive()
    {

        CurrGold = PlayerPrefs.GetInt(AConstant.ArchiveKey.CurrGold, 0);
        CurrGold = CurrGold < 0 ? 0 : CurrGold;

        AS_Level = PlayerPrefs.GetInt(AConstant.ArchiveKey.AS_Level, 0);
        AS_Level = Mathf.Max(0, AS_Level);

        Attack_Level = PlayerPrefs.GetInt(AConstant.ArchiveKey.Attack_Level, 0);
        Attack_Level = Mathf.Max(0, Attack_Level);

        Size_Level = PlayerPrefs.GetInt(AConstant.ArchiveKey.Size_Level, 0);
        Size_Level = Mathf.Max(0, Size_Level);

        CurrLevel = PlayerPrefs.GetInt(AConstant.ArchiveKey.CurrLevel, 1);
        CurrLevel = Mathf.Max(1, CurrLevel);

        UnlockSkinList = JsonConvert.DeserializeObject<List<int>>(PlayerPrefs.GetString(AConstant.ArchiveKey.UnlockSkinList, "[]"));

        CurrentSkin = PlayerPrefs.GetInt(AConstant.ArchiveKey.CurrentSkin, 0);
        if (!UnlockSkinList.Contains(CurrentSkin))
        {
            UnlockSkinList.Add(CurrentSkin);
        }

        ADebug.Log($"读存档: CurrGold:{CurrGold}，lastOutLineTime:，AS_Level:{AS_Level}，Attack_Level:{Attack_Level}，" +
                   $"Magazine_Level:，Reloading_Level:，BestScore:，RankList");
    }

    public void SaveArchive()
    {
        PlayerPrefs.SetInt(AConstant.ArchiveKey.CurrGold, CurrGold);
        PlayerPrefs.SetInt(AConstant.ArchiveKey.AS_Level, AS_Level);
        PlayerPrefs.SetInt(AConstant.ArchiveKey.Attack_Level, Attack_Level);
        PlayerPrefs.SetInt(AConstant.ArchiveKey.Size_Level, Size_Level);
        PlayerPrefs.SetInt(AConstant.ArchiveKey.CurrLevel, CurrLevel);

        PlayerPrefs.SetString(AConstant.ArchiveKey.UnlockSkinList, JsonConvert.SerializeObject(UnlockSkinList));

        PlayerPrefs.SetString(AConstant.ArchiveKey.LastOutLineTime, AGameTime.GetCurrentTimestamp().ToString());

        PlayerPrefs.SetInt(AConstant.ArchiveKey.CurrentSkin, CurrentSkin);

        ADebug.Log($"自动存档: CurrGold:{CurrGold}，LastOutLineTime:{AGameTime.GetCurrentTimestamp()}，AS_Level:{AS_Level}，Attack_Level:{Attack_Level}，" +
                   $"Magazine_Level:，Reloading_Level:，BestScore:，RankList");
    }
    #endregion

    // 攻击速度
    private float AS_BaseValue = 0.5f;
    private float AS_UpgradeValue = 0.05f;
    private int AS_UpgradeCost = 100;
    private int AS_MAX_LEVEL = 5;

    // 攻击伤害
    private int Attack_BaseValue = 2;
    private int Attack_UpgradeValue = 1;
    private int Attack_UpgradeCost = 100;
    private int Attack_MAX_LEVEL = 10;

    private int Size_BaseValue = 1;
    private int Size_UpgradeValue = 1;
    private int Size_UpgradeCost = 100;
    private int Size_MAX_LEVEL = 5;

    public float GetASValue(int level)
    {
        var currValue = AS_BaseValue - AS_UpgradeValue * (level - 1);
        return currValue;
    }

    public int GetAsCost(int level)
    {
        var cost = level * AS_UpgradeCost;
        return cost;
    }

    public float GetCurrentASValue()
    {
        return GetASValue(AS_Level);
    }

    public bool CanUpgradeAS()
    {
        return AS_Level < AS_MAX_LEVEL;
    }

    public int GetAttackValue(int level)
    {
        var currValue = Attack_BaseValue + Attack_UpgradeValue * (level - 1);
        return currValue;
    }

    public int GetAttackCost(int level)
    {
        var cost = level * Attack_UpgradeCost;
        return cost;
    }

    public int GetCurrentAttackValue()
    {
        return GetAttackValue(Attack_Level);
    }

    public bool CanUpgradeAttack()
    {
        return Attack_Level < Attack_MAX_LEVEL;
    }

    #region 关卡

    public int CurrLevel;

    public int GetLevelScoreSum(int level)
    {
        return Mathf.Clamp(GetLevelBallNum(level) * 3, 3, 50);
    }

    public int GetCurrLevelScoreSum()
    {
        return GetLevelScoreSum(CurrLevel);
    }

    public int GetLevelBallNum(int level)
    {
        return Mathf.Clamp(level * 5, 1, 100);
    }

    public int GetNextBallHp()
    {
        return Mathf.Clamp(Random.Range(CurrLevel, CurrLevel * 2) * 2, 2, 30);
    }

    #endregion

    #region 皮肤
    public int GetSkinCost(int skinIndex)
    {
        return 200;
    }

    public bool IsUnlockSkin(int skinIndex)
    {
        return UnlockSkinList.Contains(skinIndex);
    }

    public void UnlockSkin(int skinIndex)
    {
        if (UnlockSkinList.Contains(skinIndex))
        {
            return;
        }
        UnlockSkinList.Add(skinIndex);
    }

    public void ChangeSkin(int skinIndex)
    {
        if (CurrentSkin == skinIndex) return;
        CurrentSkin = skinIndex;
        AEventModule.Send(AEventType.ChangeSkin, CurrentSkin);
    }
    #endregion

    #region 升级商店

    public int GetUpgradeRateCost()
    {
        return (AS_Level + 1) * 100;
    }

    public int GetUpgradeAttackCost()
    {
        return (Attack_Level + 1) * 100;
    }

    public int GetUpgradeSizeCost()
    {
        return (Size_Level + 1) * 100;
    }

    public float GetRateValue()
    {
        return AS_BaseValue - AS_Level * 0.05f;
    }

    public int GetAttackValue()
    {
        return Attack_BaseValue * (Attack_Level + 1);
    }

    public float GetSizeValue()
    {
        return Size_BaseValue + Size_Level * 0.3f;
    }

    #endregion
}