using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SongWishLaborPart : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("WheelObj")]    public GameObject LaborLip;
[UnityEngine.Serialization.FormerlySerializedAs("WheelGameParent")]    public GameObject LaborWishViolin;
[UnityEngine.Serialization.FormerlySerializedAs("MiniGameParent")]    public GameObject SongWishViolin;
[UnityEngine.Serialization.FormerlySerializedAs("SpinPanel")]    public GameObject WindCarve;
[UnityEngine.Serialization.FormerlySerializedAs("LeftPanel")]    public GameObject LateCarve;
[UnityEngine.Serialization.FormerlySerializedAs("List_MiniGameItem")]
    public List<GameObject> Stay_SongWishWorm;

    [Header("����")]
[UnityEngine.Serialization.FormerlySerializedAs("ChessManObj")]    public GameObject DeathDieLip;
[UnityEngine.Serialization.FormerlySerializedAs("ChessManStartObj")]    public GameObject DeathDieScourLip;

    private float GoalKilogram= 3.0f;  // ��ת��ʱ��
    private int GoalReform= 3;        // ������תȦ������ǿ����Ч����
    private Ease GoalWool= Ease.OutCubic; // ��ת��������
    private bool _UpMilkweed; // ����Ƿ�������ת
    private int _CranialReign= 0;     // ��ǰĿ��λ������

    private float PrayAppeal= 1f;       // ��Ծ�߶�
    private float PrayKilogram= 0.3f;     // ������Ծʱ��
    private Ease WhatWool= Ease.OutQuad; // �ƶ���������

    private Vector3 _DownwardEvery;   // ���ӳ�ʼ����
[UnityEngine.Serialization.FormerlySerializedAs("IsOpenMiniGame")]
    public bool MeAsiaSongWish;

    private int _LordScourMobX= 310;
    private int _LordSerum= 125;
    void Start()
    {
        MeAsiaSongWish = false;
        _DownwardEvery = transform.localScale;
        SongWishLaborAuto();
    }


    //ʹ��С��Ϸ
    public void SumSongWishLabor()
    {
        if (!MeAsiaSongWish)
        {
            SongWishLaborLowa();
            MeAsiaSongWish = true;
        }
        SongWishDishClip();
       
    }

    //�ر�С��Ϸ����
    public void SongWishLaborAuto()
    {
        MeAsiaSongWish = false;
        LaborWishViolin.SetActive(false);
        SongWishViolin.SetActive(false);
        LateCarve.SetActive(true);
        WindCarve.SetActive(true);
    }

    //չʾС��Ϸ����
    public void SongWishLaborLowa()
    {
        LaborWishViolin.SetActive(true);
        SongWishViolin.SetActive(true);
        LateCarve.SetActive(false);
        WindCarve.SetActive(false);
        //MiniGameIconInit();
    }

    #region ˽�з���


    //С��Ϸ��list����
    public void SongWishDishClip(Action action = null)
    {
        var data = SlotMiniDataManager.VasCerebral().GetSlotMiniGameData();
        for (int i = 0; i < Stay_SongWishWorm.Count; i++)
        {
            int index = data[i];
            if (SyntaxNail.MeBluff() && index == 3)
            {
                index = 4;
            }
            Stay_SongWishWorm[i].GetComponent<Image>().sprite = HatchMortise.Instance.MythSongWishIndigoFlush[index];
        }
        SpearSongWish();
        SongWishDishHerd();
    }

    public void SpearSongWish()
    {
        DeathDieLip.transform.localPosition = Stay_SongWishWorm[0].transform.localPosition;
        SpearLabor();
    }

    /// <summary>
    /// ����С��Ϸ����
    /// </summary>
    public void SongWishDishHerd()
    {
        Sequence miniSq = DOTween.Sequence();
        for (int i = 0; i < Stay_SongWishWorm.Count; i++)
        {
            Stay_SongWishWorm[i].transform.localPosition = new Vector3(_LordScourMobX, Stay_SongWishWorm[i].transform.localPosition.y,0);
        }
        for (int i = 0; i < Stay_SongWishWorm.Count; i++)
        {
            miniSq.Append(Stay_SongWishWorm[i].transform.DOLocalMoveX(_LordScourMobX - i * _LordSerum, 0.05f * i));
        }
        miniSq.AppendCallback(()=> {
            
        });
    }

    public void StripeSongWish()
    {
        int index = SlotMiniDataManager.VasCerebral().CurMiniGameWheelIndex;
        WindMyReign(index);
    }

    /// <summary>
    /// ��ת��ָ������λ��
    /// </summary>
    /// <param name="targetIndex">Ŀ��������0~7��</param>
    private void WindMyReign(int targetIndex)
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
                
                // ��ȷ�������սǶȣ����⸡����
                LaborLip.transform.eulerAngles = new Vector3(0, 0, targetAngle);
                _UpMilkweed = false;
                RaiseThe.VasCerebral().WorkHammer(RaiseCold.UIMusic.Sound_Wheel_Stop);
                Debug.Log($"��ת��ɣ���ǰλ������: {targetIndex}");
                int index = SlotMiniDataManager.VasCerebral().CurMiniGameIndex;
                StartCoroutine(YewDeathReign(index));
                //JumpToIndex(index);
            });
    }


    /// <summary>
    /// ��������λ��
    /// </summary>
    /// <param name="index"></param>
    IEnumerator YewDeathReign(int index)
    {
        for (int i = 0; i < Stay_SongWishWorm.Count; i++)
        {
            if (i <= index && i != 0)
            {
                TentMyReign(i);
                RaiseThe.VasCerebral().WorkHammer(RaiseCold.UIMusic.Sound_Chess_jump);
                yield return new WaitForSeconds(0.5f);
            }
        }
        yield return new WaitForSeconds(0.5f);
        SlotMiniDataManager.VasCerebral().OpenMiniGamePanel();
    }

    /// <summary>
    /// ����ת�̵���ʼλ�ã���ѡ��
    /// </summary>
    private void SpearLabor()
    {
        LaborLip.transform.DOKill(); // ֹͣ���ж���
        LaborLip.transform.eulerAngles = Vector3.zero;
        _UpMilkweed = false;
    }

    // ֱ����ת��ָ������λ��
    private void TentMyReign(int index)
    {
        if (index < 0 || index >= Stay_SongWishWorm.Count)
        {
            Debug.LogError("����������Χ��");
            return;
        }
        _CranialReign = index;
        TentMyHillUnbroken();
    }


    // ��ת���б��е���һ��λ��
    private void TentMyHillUnbroken()
    {
        if (_CranialReign >= Stay_SongWishWorm.Count)
        {
            Debug.LogWarning("�ѵ������һ��λ�ã�");
            return;
        }

        Vector3 startPos = DeathDieLip.transform.position;
        Vector3 targetPos = Stay_SongWishWorm[_CranialReign].transform.position;
        // �����������м��
        Vector3 midPoint = (startPos + targetPos) / 2;
        midPoint.y += PrayAppeal;
        // ������������
        Sequence sequence = DOTween.Sequence();
        
        // 1. ��������Ծ
        sequence.Append(

            DeathDieLip.transform.DOPath(new[] { startPos, midPoint, targetPos }, PrayKilogram, PathType.CatmullRom)
                .SetEase(WhatWool)

        );

        /*// 2. ���Ŷ�������Ծʱ���
        sequence.Join(
            ChessManObj.transform.DOScale(_originalScale * 1.2f, jumpDuration / 2)
                .SetLoops(2, LoopType.Yoyo)
        );*/
    }
    #endregion


    

    

    
}
