using System;
using UnityEngine;
using UnityEngine.UI;

public class OperatorItem : AUIWidget
{
    public Button btn;
    public Image img;
    
    private bool _isUsed = false;

    public bool IsUsed
    {
        get { return _isUsed; }
        set
        {
            _isUsed = value;
            SetColor(value ? Color.green : Color.white);
        }
    }
    public OperatorType operatorType;

    private void Start()
    {
        btn.onClick.AddListener(() =>
        {
            A_AudioManager.Instance.PlaySound("ClickBtn");
            AEventModule.Send(AEventType.ClickOperator, this);
        });
    }

    public void Init(OperatorType operatorType)
    {
        this.operatorType = operatorType;
        IsUsed = false;
        EnableInteractable(true);
        switch (operatorType)
        {
            case OperatorType.Add:
                img.sprite = AGameManager.Instance.OperatorSprites[0];
                break;
            case OperatorType.Subtract:
                img.sprite = AGameManager.Instance.OperatorSprites[1];
                break;
            case OperatorType.Multiply:
                img.sprite = AGameManager.Instance.OperatorSprites[2];
                break;
            case OperatorType.Divide:
                img.sprite = AGameManager.Instance.OperatorSprites[3];
                break;
            default:
                break;
        }
    }
    
    public void SetColor(Color color)
    {
        img.color = color;
    }

    public void EnableInteractable(bool enable)
    {
        btn.interactable = enable;
    }

}