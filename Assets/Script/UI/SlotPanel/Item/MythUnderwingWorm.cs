using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MythUnderwingWorm : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("symbols")]
    public Transform[] Musical; // �洢������Ԫ��
[UnityEngine.Serialization.FormerlySerializedAs("symbolHeight")]    public float RepairAppeal= 200f; // ÿ��Ԫ�صĸ߶�
    private float FungusKilogram= 0.05f; // ����һ�εĳ���ʱ��
[UnityEngine.Serialization.FormerlySerializedAs("scrollCount")]    //���index��0�����ǵ㲻���м䣬��Ҫ���ϵ�Ų�����м�λ�õĴ���
    //��Ҫʲô��һ�£�ÿ11��һ�֣�1��ʼ�ǵ�
    public int FungusBasin= 27; // ��������
[UnityEngine.Serialization.FormerlySerializedAs("playIndex")]
    public int MuteReign;

    private List<Vector3> Stay_WormMob;
    private void Awake()
    {
        Stay_WormMob = new List<Vector3>();
        for (int i = 0; i < Musical.Length; i++)
        {
            var pos = Musical[i].transform.localPosition;
            Stay_WormMob.Add(new Vector3(pos.x, pos.y, pos.z));
        }
    }

    void Start()
    {
        //SetScorllNumber(1,1);List_ItemPos = new List<Vector3>();
        
    }

    public void TenuousWormClip()
    {
        for (int i = 0; i < Musical.Length; i++)
        {
            Musical[i].transform.localPosition = Stay_WormMob[i];
        }
    }


    public void YewScorllLiquid(int index,int scroll = 1, int factor = 1)
    {
        MuteReign = index;
        FungusBasin = 5+11*factor + scroll;
        
        ScourDigest();
    }

    public void ScourDigest()
    {
        Sequence sequence = DOTween.Sequence();
        for (int i = 0; i < Musical.Length; i++)
        {
            int nextIndex = (i + 1) >= Musical.Length ? 0 : (i + 1);
            float targetY = Musical[nextIndex].localPosition.y;
            sequence.Join(Musical[i].DOLocalMoveY(targetY, FungusKilogram).SetEase(Ease.Linear));
        }
        sequence.OnComplete(()=> {
            FungusBasin--;
            ScourDigest();
        });

        if (FungusBasin == 0)
        {
            sequence.OnComplete(() =>
            {
                // ������ɺ�Ĵ���
                Debug.Log("�������");
                SlotMiniDataManager.VasCerebral().ChangeMiniGameSlotPlayAnimEnd(MuteReign, true);
            });
        }
    }


}

