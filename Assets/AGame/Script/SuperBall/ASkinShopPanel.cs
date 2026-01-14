using System;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class ASkinShopPanel : AUIWindow
{
    public Button UnlockBtn;
    public Button NextlevelBtn;
    public Button LeftSkinBtn;
    public Button RightSkinBtn;
    public Image SkinImage;
    
    private Action onCloseAction;
    
    private int currSkinIndex;

    public override void OnCreate()
    {
        base.OnCreate();
        UnlockBtn.onClick.AddListener((() =>
        {
            A_AudioManager.Instance.PlaySound("ClickBtn");
            if (AGameManager.Instance.GetCurrGold() < AGameManager.Instance.GetSkinCost(currSkinIndex))
            {
                ADebug.Log("金币不足");
                return;
            }
            
            AGameManager.Instance.UnlockSkin(currSkinIndex);
            AGameManager.Instance.ChangeGold(-AGameManager.Instance.GetSkinCost(currSkinIndex));
            OnRefresh();
        }));
        NextlevelBtn.onClick.AddListener((() =>
        {
            A_AudioManager.Instance.PlaySound("ClickBtn");
            if (AGameManager.Instance.IsUnlockSkin(currSkinIndex))
            {
                // AGameManager.Instance.CurrentSkin = currSkinIndex;
                AGameManager.Instance.ChangeSkin(currSkinIndex);
            }
            CloseUI();
        }));
        LeftSkinBtn.onClick.AddListener((() =>
        {
            A_AudioManager.Instance.PlaySound("ClickBtn");
            currSkinIndex--;
            OnRefresh();
        }));
        RightSkinBtn.onClick.AddListener((() =>
        {
            A_AudioManager.Instance.PlaySound("ClickBtn");
            currSkinIndex++;
            OnRefresh();
        }));
        
        currSkinIndex = AGameManager.Instance.CurrentSkin;
        AGameModule.Base.PauseGame();
    }

    public override void OnClose()
    {
        base.OnClose();
        AGameModule.Base.ResumeGame();
        onCloseAction?.Invoke();
    }

    public override void OnRefresh()
    {
        base.OnRefresh();
        onCloseAction = (Action)UserData;
        if (currSkinIndex <= 0)
        {
            currSkinIndex = 0;
            LeftSkinBtn.gameObject.SetActive(false);
            RightSkinBtn.gameObject.SetActive(true);
        }
        else if (currSkinIndex >= AGameManager.Instance.CardSprites.Length - 1)
        {
            currSkinIndex = AGameManager.Instance.CardSprites.Length - 1;
            RightSkinBtn.gameObject.SetActive(false);
            LeftSkinBtn.gameObject.SetActive(true);
        }
        else
        {
            LeftSkinBtn.gameObject.SetActive(true);
            RightSkinBtn.gameObject.SetActive(true);
        }
        
        SkinImage.sprite = AGameManager.Instance.CardSprites[currSkinIndex];
        // SkinImage.SetNativeSize();
        
        UnlockBtn.gameObject.SetActive(!AGameManager.Instance.IsUnlockSkin(currSkinIndex));
    }
    
}