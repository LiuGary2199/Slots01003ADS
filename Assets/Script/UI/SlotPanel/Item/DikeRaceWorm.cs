using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DikeRaceWorm : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("front")]    public GameObject Churn;
[UnityEngine.Serialization.FormerlySerializedAs("back")]    public GameObject Pram;
[UnityEngine.Serialization.FormerlySerializedAs("ItemButton")]    public Button WormPueblo;
[UnityEngine.Serialization.FormerlySerializedAs("BackIcon")]    public GameObject BuzzIcon;
[UnityEngine.Serialization.FormerlySerializedAs("BackCash")]    public GameObject BuzzBoss;
[UnityEngine.Serialization.FormerlySerializedAs("CashText")]    public Text BossFirm;
[UnityEngine.Serialization.FormerlySerializedAs("backImage")]    public Image PramQuick;
[UnityEngine.Serialization.FormerlySerializedAs("flipDuration")]    public float RiftKilogram= 0.5f; // ����ʱ��
[UnityEngine.Serialization.FormerlySerializedAs("isFlipped")]    public bool UpSubsist= false;   // ��ǰ״̬
[UnityEngine.Serialization.FormerlySerializedAs("ChipItemType")]
    public LuckyChipType DikeWormCold;
    private double _ToyTemper;
    void Start()
    {
        // �󶨰�ť����¼�
        WormPueblo.onClick.AddListener(DampZone);
        //back.SetActive(false); // ��ʼ���ر���
        RaceClip();
    }

    public void RaceWormClip(LuckyChipType type,float rewardNum)
    {
        RaceClip();
        DikeWormCold = type;
        _ToyTemper = rewardNum;
        BuzzIcon.gameObject.SetActive(type != LuckyChipType.Cash);
        BuzzBoss.gameObject.SetActive(type == LuckyChipType.Cash);
        BuzzBoss.transform.localRotation = new Quaternion(0, 180, 0, 0);
        BuzzBoss.GetComponent<Image>().sprite = SlotDataManager.instance.GetAppleSpriteCash();
        BossFirm.text = _ToyTemper.ToString();
        if (type != LuckyChipType.Cash)
        {
            PramQuick.sprite = Resources.Load<Sprite>("Art/Tex/FlopGame/AsideTemper_" +type.ToString());
            PramQuick.transform.localRotation = new Quaternion(0, 180, 0, 0);
            PramQuick.SetNativeSize();
        }
    }
    private void RaceClip()
    {
        Churn.SetActive(true);
        Pram.SetActive(false);
        UpSubsist = false;
        this.transform.localRotation = new Quaternion(0, 0, 0, 0);
        this.transform.DOKill();
    }

    /// <summary>
    /// ���ر���
    /// </summary>
    public void AutoVasBuzz()
    {
        // ��һ������ Y ����ת�� 90 �ȣ��������棩
        transform.DORotate(new Vector3(0, 270, 0), RiftKilogram / 2)
           .SetEase(Ease.OutQuad).OnComplete(() =>
           {
               Churn.SetActive(true);
               Pram.SetActive(false);
               UpSubsist = false;
               transform.DORotate(new Vector3(0, 360, 0), RiftKilogram / 2)
                .OnComplete(() =>
                {
                    
                });
           });
    }

    
    public void DampZone()
    {
        if (DOTween.IsTweening(transform)) return; // ��ֹ�ظ����
        RaiseThe.VasCerebral().WorkHammer(RaiseCold.UIMusic.Sound_Scratch_Click);
        // ��һ������ Y ����ת�� 90 �ȣ��������棩
        transform.DORotate(new Vector3(0, 90, 0), RiftKilogram / 2)
           .SetEase(Ease.OutQuad).OnComplete(() =>
           {
               RaiseThe.VasCerebral().WorkHammer(RaiseCold.UIMusic.Sound_Scratch_End);
               AutoVasLunar();
               
           });
    }

    /// <summary>
    /// ��������
    /// </summary>
    public void AutoVasLunar()
    {
        Churn.SetActive(false);
        Pram.SetActive(true);
        UpSubsist = true;
        // �ڶ�����������ת�� 180 �ȣ���ʾ���棩
        transform.DORotate(new Vector3(0, 180, 0), RiftKilogram / 2)
            .OnComplete(() => {
                FlopGameManager.VasCerebral().SendFlopGameItemType(DikeWormCold);
                if (DikeWormCold == LuckyChipType.Cash)
                {
                    HayCarvePart.instance.BossRotSandstone(null, _ToyTemper);
                }
            });
    }


    IEnumerator ArenaAutoVasBuzz()
    {
        yield return new WaitForSeconds(1f);
        AutoVasBuzz();
    }

}
