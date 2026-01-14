using UnityEngine;
using UnityEngine.UI;

/// <summary> 屏蔽界面 阻止玩家操作 退出游戏 </summary>
public class AlphaCarve : VaryUICajun
{
[UnityEngine.Serialization.FormerlySerializedAs("InfoText")]    public Text TossFirm;
[UnityEngine.Serialization.FormerlySerializedAs("QuitBtn")]    public Button EpicJar;

    private void Start()
    {
        EpicJar.onClick.AddListener(Application.Quit);
    }

    public void LowaToss(string info)
    {
        TossFirm.text = info;
    }
}
