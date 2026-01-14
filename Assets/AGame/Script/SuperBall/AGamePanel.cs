using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class AGamePanel : AUIWindow
{
    public override bool FullScreen => true;
    
    public Text LevelText;
    public Transform endPos;
    public Text GoldText;
    public CardItem[] CardItems;
    public Transform[] CardItemPos;
    public OperatorItem[] OperatorItems;
    public Button BtnAnswer;
    public Button BtnReset;
    public Button BtnShop;
    public Button BtnSetting;
    private ExpressionsData expressionsData;

    private int[] nums;
    
    public override void OnCreate()
    {
        base.OnCreate();
        
        BtnAnswer.onClick.AddListener(() =>
        {
            A_AudioManager.Instance.PlaySound("ClickBtn");
            ADebug.Log("点击了答案");
            var ans = TwentyFourPointGame.DebugPrintProblem(nums);
            ShowUI<AAnsPanel>(ans);
        });
        
        BtnReset.onClick.AddListener(() =>
        {
            A_AudioManager.Instance.PlaySound("ClickBtn");
            ADebug.Log("点击了重置");
            AGameManager.Instance.GameState = AGameState.Playing;
            InitializeGame(true);
        });
        
        BtnShop.onClick.AddListener(() =>
        {
            A_AudioManager.Instance.PlaySound("ClickBtn");
            ShowUI<ASkinShopPanel>();
        });
        
        BtnSetting.onClick.AddListener(() =>
        {
            A_AudioManager.Instance.PlaySound("ClickBtn");
            ShowUI<ASettingPanel>(new Action(() =>
            {
                AGameManager.Instance.GameState = AGameState.Playing;
                InitializeGame(true);
            }));
        });
        
        AEventModule.AddEvent<CardItem>(AEventType.ClickCard, OnClickCard);
        AEventModule.AddEvent<OperatorItem>(AEventType.ClickOperator, OnClickOperator);
        AEventModule.AddEvent<int>(AEventType.ChangeGold, OnChangeGold);
        
        expressionsData = new ExpressionsData();
    }

    private void OnChangeGold(int gold)
    {
        GoldText.text = AGameManager.Instance.GetCurrGold().ToString();
    }

    private void OnClickOperator(OperatorItem operatorItem)
    {
        if (operatorItem.IsUsed)
        {
            ADebug.Log("取消" + operatorItem.operatorType);
            operatorItem.IsUsed = false;
            expressionsData.RemoveOperator(operatorItem);
        }
        else
        {
            if (expressionsData.AddOperator(operatorItem))
            {
                ADebug.Log("添加" + operatorItem.operatorType);
                operatorItem.IsUsed = true;
            }
        }
        
    }

    private void OnClickCard(CardItem card)
    {
        if (card.IsUsed)
        {
            ADebug.Log("取消" + card.num);
            card.IsUsed = false;
            expressionsData.RemoveNum(card);
        }
        else
        {
            if (expressionsData.AddNum(card))
            {
                ADebug.Log("添加" + card.num);
                card.IsUsed = true;
                if (expressionsData.state == ExpressionsState.Right)
                {
                    expressionsData.card1.DOFade(0, 0.5f);
                    //todo 合并
                    card.EnableInteractable(false);
                    expressionsData.card1.transform.DOMove(CardItemPos[card.pos].position, 0.5f).OnComplete(() =>
                    {
                        card.EnableInteractable(true);
                        expressionsData.card1.gameObject.SetActive(false);
                        //todo 计算结果
                        var result = expressionsData.Result;
                        ADebug.Log($"计算结果：{result}");
                        expressionsData.Reset();
                        card.Init(result, card.pos);
                        card.IsUsed = true;
                        expressionsData.AddNum(card);
                        ResetOperator();
                        

                        bool isOver = true;
                        foreach (var cardItem in CardItems)
                        {
                            if (!cardItem.IsUsed)
                            {
                                isOver = false;
                                break;
                            }
                        }

                        if (isOver)
                        {
                            foreach (var operatorItem in OperatorItems)
                            {
                                operatorItem.EnableInteractable(false);
                            }
                            card.EnableInteractable(false);
                            if (result == 24)
                            {
                                ADebug.Log("游戏胜利");
                                card.transform.DOLocalMove(endPos.localPosition, 0.5f).OnComplete(() =>
                                {
                                    OnCompletedLevel();
                                });
                            }
                            else
                            {
                                ADebug.Log("游戏失败");
                                card.transform.DOLocalMove(endPos.localPosition, 0.5f).OnComplete(() =>
                                {
                                    OnGameLose(result);
                                });
                                
                            }
                        }
                    });
                }
            }
        }
    }
    
    public override void OnClose()
    {
        base.OnClose();
        
     }

    public override void OnRefresh()
    {
        base.OnRefresh();
        InitializeGame();
    }

    private void InitializeGame(bool isReset = false)
    {
        AGameManager.Instance.GameState = AGameState.Playing;
        GoldText.text = AGameManager.Instance.GetCurrGold().ToString();
        expressionsData.Reset();
        LevelText.text = $"LEVEL {AGameManager.Instance.CurrLevel}";
        if (!isReset)
        {
            nums = TwentyFourPointGame.GenerateNewNumbers();
        }
        for (int i = 0; i < CardItems.Length; i++)
        {
            var card = CardItems[i];
            card.Init(nums[i], i);
            card.transform.position = CardItemPos[i].position;
            card.gameObject.SetActive(true);
        }

        ResetOperator();
        
        foreach (var operatorItem in OperatorItems)
        {
            operatorItem.EnableInteractable(true);
        }

        // TwentyFourPointGame.DebugPrintProblem();
    }
    
    public void ResetOperator()
    {
        for (int i = 0; i < OperatorItems.Length; i++)
        {
            var operatorItem = OperatorItems[i];
            operatorItem.Init((OperatorType)i);
        }
    }
    
    private void OnGameLose(int result)
    {
        AGameManager.Instance.GameState = AGameState.Lose;
        ShowUI<ALosePanel>(result, new Action(() =>
        {
            AGameManager.Instance.GameState = AGameState.Playing;
            InitializeGame(true);
        }));
        
    }

    private void OnCompletedLevel()
    {
        AGameManager.Instance.GameState = AGameState.Win;
        
        ShowUI<ASettlementPanel>(new Action((() =>
        {
            AGameManager.Instance.GameState = AGameState.Playing;
            AGameManager.Instance.CurrLevel++;
            InitializeGame();
        })));
    }
} 
