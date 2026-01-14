using UnityEngine;
using UnityEngine.UI;

public class AAnsPanel : AUIWindow
{
    public Text AnsText;
    public GameObject Toips;
    public Button GetBtn;
    public Button ADBtn;
    public Button CloseBtn;
    
    private string ans;
    
    public override void OnCreate()
    {
        base.OnCreate();
        GetBtn.onClick.AddListener((() =>
        {
            A_AudioManager.Instance.PlaySound("ClickBtn");
            if (AGameManager.Instance.GetCurrGold() < 50)
            {
                ADebug.Log("金币不足");
                return;
            }
            AGameManager.Instance.ChangeGold(-50);
            Toips.SetActive(false);
            AnsText.text = ans;
            GetBtn.gameObject.SetActive(false);
            ADBtn.gameObject.SetActive(false);
        }));
        ADBtn.onClick.AddListener((() =>
        {
            A_AudioManager.Instance.PlaySound("ClickBtn");
            A_ADManager.Instance.playRewardVideo((success) =>
            {
                if (success)
                {
                    Toips.SetActive(false);
                    AnsText.text = ans;
                    GetBtn.gameObject.SetActive(false);
                    ADBtn.gameObject.SetActive(false);
                }
            }, "1");
        }));
        CloseBtn.onClick.AddListener(CloseUI);
    }

    public override void OnRefresh()
    {
        base.OnRefresh();

        ans = (string)UserDatas[0];
        AnsText.text = "";
        Toips.SetActive(true);
        GetBtn.gameObject.SetActive(true);
        ADBtn.gameObject.SetActive(true);
    }
}