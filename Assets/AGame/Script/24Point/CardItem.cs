using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class CardItem : AUIWidget
{
    public Button btn;
    public Image img;
    public Text txtNum;
    public int num;
    public int pos;
    private bool _isUsed = false;
    public CanvasGroup canvasGroup;

    public bool IsUsed
    {
        get { return _isUsed; }
        set
        {
            _isUsed = value;
            SetCardSkin();
        }
    }

    private void Start()
    {
        btn.onClick.AddListener(() =>
        {
            A_AudioManager.Instance.PlaySound("ClickBtn");
            AEventModule.Send(AEventType.ClickCard, this);
        });
        AEventModule.AddEvent<int>(AEventType.ChangeSkin, ChangeSkin);
    }

    private void ChangeSkin(int skin)
    {
        SetCardSkin();
    }

    public void Init(int num, int pos)
    {
        this.num = num;
        this.pos = pos;
        txtNum.text = num.ToString();
        IsUsed = false;
        canvasGroup.alpha = 1;
        
        EnableInteractable(true);
    }

    public void DOFade(float alpha, float duration)
    {
        canvasGroup.DOFade(alpha, duration);
    }
    
    public void SetCardSkin()
    {
        if (_isUsed)
        {
            img.sprite = AGameManager.Instance.GetCardSelectCurrSkin();
            AGameManager.Instance.SetNumSelectCurrColor(txtNum);
        }
        else
        {
            img.sprite = AGameManager.Instance.GetCardCurrSkin();
            AGameManager.Instance.SetNumCurrColor(txtNum);
        }
    }

    public void EnableInteractable(bool enable)
    {
        btn.interactable = enable;
    }

}