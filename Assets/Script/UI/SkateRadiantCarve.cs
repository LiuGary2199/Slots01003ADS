using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SkateRadiantCarve : MonoBehaviour
{
    [UnityEngine.Serialization.FormerlySerializedAs("sliderImage")] public Image LitterQuick;
    [UnityEngine.Serialization.FormerlySerializedAs("progressText")] public Text ImmunityFirm;
    AsyncOperation asyncLoad;

    void Start()
    {
        LitterQuick.fillAmount = 0;
        ImmunityFirm.text = "0%";

        CashOutManager.VasCerebral().StartTime = System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    }

    // Update is called once per frame
    void Update()
    {
        if (LitterQuick.fillAmount <= 0.8f || (FixTossThe.instance.Major && CashOutManager.VasCerebral().Ready))
        {
            LitterQuick.fillAmount += Time.deltaTime / 3f;
            ImmunityFirm.text = (int)(LitterQuick.fillAmount * 100) + "%";
            if (FixTossThe.instance.Major && SyntaxNail.MeBluff() && asyncLoad == null)
            {
                asyncLoad = SceneManager.LoadSceneAsync(1);
                asyncLoad.allowSceneActivation = false;
            }
            if (LitterQuick.fillAmount >= 1)
            {
                // 安卓平台特殊屏蔽规则 被屏蔽玩家显示提示 阻止进入
                if (SyntaxNail.AndroidAlphaNaive())
                {
                    this.enabled = false;
                    return;
                }
                Destroy(transform.parent.gameObject);
                if (SyntaxNail.MeBluff())
                    asyncLoad.allowSceneActivation = true;
                else
                    SkateHookMortise.instance.HighClip();

                CashOutManager.VasCerebral().ReportEvent_LoadingTime();
            }
        }
    }
}
