using System;
using UnityEngine.UI;

public class ASettlementPanel : AUIWindow
{
    public Text NumText;
    public Image Icon;
    public Button GetButton;
    private Action OnNextLevel;
    
    public override void OnCreate()
    {
        base.OnCreate();
        
        GetButton.onClick.AddListener(() =>
        {
            A_AudioManager.Instance.PlaySound("ClickBtn");
            AGameManager.Instance.ChangeGold(50);
            OnNextLevel?.Invoke();
            CloseUI();
        });
        
        A_AudioManager.Instance.PlaySound("Over");
    }

    public override void OnRefresh()
    {
        base.OnRefresh();
        OnNextLevel = (Action)UserDatas[0];
        NumText.text = "24";
        AGameManager.Instance.SetNumCurrColor(NumText);
        Icon.sprite = AGameManager.Instance.GetCardCurrSkin();
    }
}