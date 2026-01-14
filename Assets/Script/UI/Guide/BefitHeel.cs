using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BefitHeel : MonoBehaviour
{
    public static BefitHeel instance;
[UnityEngine.Serialization.FormerlySerializedAs("RectMask")]
    public GameObject CostHeel;       // ��͸������
[UnityEngine.Serialization.FormerlySerializedAs("LucentMask")]    public GameObject AccordHeel;   // ͸�����ֲ�
[UnityEngine.Serialization.FormerlySerializedAs("Hand")]    public GameObject Know;

    private void Awake()
    {
        instance = this;
    }

    public void YewKnowSoften(bool isActive)
    {
        Know.SetActive(isActive);
    }

    public void LowaBeforeHeel()
    {
        CostHeel.SetActive(false);
        AccordHeel.SetActive(true);
    }

    public void LowaBefit(GameObject _target, string text)
    {
        AccordHeel.SetActive(false);
        CostHeel.SetActive(true);
        CostBefitHeel.instance.LowaBefit(_target, text);
    }

    public void AutoBefit()
    {
        AccordHeel.SetActive(false);
        CostHeel.SetActive(false);
    }

    public void AutoBeforeHeel()
    {
        AccordHeel.SetActive(false);
    }
}
