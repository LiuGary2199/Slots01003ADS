using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ExhibitorLaborCarve : VaryUICajun
{
[UnityEngine.Serialization.FormerlySerializedAs("WheelObj")]    public GameObject LaborLip;
[UnityEngine.Serialization.FormerlySerializedAs("List_WheelItem")]
    public List<GameObject> Stay_LaborWorm;
[UnityEngine.Serialization.FormerlySerializedAs("List_BigWinText")]
    public List<Text> Stay_EelCryFirm;

    [Header("��ת����")]
    [SerializeField] private float GoalKilogram= 3.0f;  // ��ת��ʱ��
    [SerializeField] private int GoalReform= 3;        // ������תȦ������ǿ����Ч����
    [SerializeField] private Ease GoalWool= Ease.OutCubic; // ��ת��������

    private bool _UpMilkweed; // ����Ƿ�������ת

    protected override void Awake()
    {
        base.Awake();
       
    }

    public override void Display()
    {
        base.Display();
        SpearLabor();
        YewLaborCarve();
        int index =SlotMiniDataManager.VasCerebral().GetMiniGameWheelIndex();
        WindMyReign(index);
    }

    private void YewLaborCarve()
    {
        var data = SlotMiniDataManager.VasCerebral().GetMiniGameWheelData();
        for (int i = 0; i < data.Count; i++)
        {
            if (data[i].number != 1 && Stay_LaborWorm[i].transform.childCount > 0)
            {
                Stay_LaborWorm[i].GetComponent<Image>().sprite = SlotDataManager.instance.GetAppleSpriteCash();
                Text cashText = Stay_LaborWorm[i].transform.GetChild(0).GetComponent<Text>();
                cashText.text = data[i].number.ToString();
            }
        }

        var wilddata = SlotDataManager.instance.GetMoreWildReward();
        
        for (int i = 0; i < Stay_EelCryFirm.Count; i++)
        {
            string str = SyntaxNail.MeBluff() ? "" : "$";
            Stay_EelCryFirm[i].text = str+ wilddata[i].ToString("f2");
        }
    }

    /// <summary>
    /// ��ת��ָ������λ��
    /// </summary>
    /// <param name="targetIndex">Ŀ��������0~7��</param>
    public void WindMyReign(int targetIndex)
    {
        if (_UpMilkweed)
        {
            Debug.LogWarning("ת��������ת�У������ظ�����");
            return;
        }

        if (targetIndex < 0 || targetIndex >= 8)
        {
            Debug.LogError($"���� {targetIndex} ������Χ (0-7)");
            return;
        }

        _UpMilkweed = true;

        // ����Ŀ��Ƕȣ���ʱ�뷽��
        float targetAngle = -45 * targetIndex;

        // ��������ת�Ƕȣ����Ӷ���Ȧ����
        float totalAngle = GoalReform * 360 + targetAngle;
        RaiseThe.VasCerebral().WorkHammer(RaiseCold.UIMusic.Sound_Wheel_Rolling);
        // ʹ��DOTween��ת
        LaborLip.transform.DORotate(
                new Vector3(0, 0, totalAngle),
                GoalKilogram,
                RotateMode.FastBeyond360
            )
            .SetEase(GoalWool)
            .OnComplete(() =>
            {
                RaiseThe.VasCerebral().WorkHammer(RaiseCold.UIMusic.Sound_Wheel_Stop);
                // ��ȷ�������սǶȣ����⸡����
                LaborLip.transform.eulerAngles = new Vector3(0, 0, targetAngle);
                _UpMilkweed = false;
                AdeptUIHoof(nameof(ExhibitorLaborCarve));
                Debug.Log("--------------------------------------      ת��  �� " + targetIndex);
                SlotMiniDataManager.VasCerebral().OpenMiniGameWheelRewardPanel(targetIndex);
                Debug.Log($"��ת��ɣ���ǰλ������: {targetIndex}");

            });
    }

    /// <summary>
    /// ����ת�̵���ʼλ�ã���ѡ��
    /// </summary>
    public void SpearLabor()
    {
        LaborLip.transform.DOKill(); // ֹͣ���ж���
        LaborLip.transform.eulerAngles = Vector3.zero;
        _UpMilkweed = false;
    }

}
