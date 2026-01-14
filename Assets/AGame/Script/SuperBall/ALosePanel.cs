using System;
using UnityEngine.UI;

public class ALosePanel : AUIWindow
{
    public Text NumText;
    public Image Icon;
    public Button ReplayBtn;
    
    private Action OnReplay;
    
    public override void OnCreate()
    {
        base.OnCreate();
        ReplayBtn.onClick.AddListener((() =>
        {
            OnReplay?.Invoke();
            CloseUI();
        }));
    }

    public override void OnRefresh()
    {
        base.OnRefresh();

        var num = (int)UserDatas[0];
        OnReplay = UserDatas[1] as Action;
        NumText.text = $"{num}";
        Icon.sprite = AGameManager.Instance.GetCardCurrSkin();
        AGameManager.Instance.SetNumCurrColor(NumText);
    }
}