using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MythBluePart : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("LineParent")]    public GameObject BlueViolin;
[UnityEngine.Serialization.FormerlySerializedAs("LineItem")]    public GameObject BlueWorm;
    //�ߵĶ����
    private ReliefDish _BlueWormDish;
    /// <summary>
    /// ���ֵ���
    /// </summary>
    private List<MythBlueWorm> Stay_MythBlueWorm;


    private void Start()
    {
        Stay_MythBlueWorm = new();
        BlueWormDishClip();
    }


    /// <summary>
    /// ���ߵ���ʾ
    /// </summary>
    public void MythTemperBlueLowa(Dictionary<int, AwardWinningData> data)
    {
        /*SlotRewardLineHide();
        foreach (var item in data)
        {
            GameObject obj = _LineItemPool.Get();
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localScale = Vector3.one * 0.65f;
            MythBlueWorm line = obj.GetComponent<MythBlueWorm>();
            line.SetLineItemInfo(item.Key);
            line.gameObject.SetActive(false);
            List_SlotLineItem.Add(line);
        }
        if (List_SlotLineItem.Count > 0)
        {
            StartCoroutine(nameof(LoopDisplayLine));
        }*/
    }

    IEnumerator ArchWhetherBlue()
    {
        int index = 0;
        while (true)
        {
            OneLineDisplay(index);
            index++;
            if (index >= Stay_MythBlueWorm.Count)
            {
                yield return new WaitForSeconds(1.5f);
                index = 0;
                BlueWhetherDeplorable(true);
            }
            yield return new WaitForSeconds(1.5f);
        }
    }
    /// <summary>
    /// ��������ʾ
    /// </summary>
    /// <param name="index"></param>

    private void OneLineDisplay(int index)
    {
        BlueWhetherDeplorable(false);
        Stay_MythBlueWorm[index].gameObject.SetActive(true);
    }

    /// <summary>
    /// ���н����߶εĿ���
    /// </summary>
    /// <param name="isShow"></param>
    private void BlueWhetherDeplorable(bool isShow)
    {
        for (int i = 0; i < Stay_MythBlueWorm.Count; i++)
        {
            Stay_MythBlueWorm[i].gameObject.SetActive(isShow);
        }
    }

    /// <summary>
    /// �����ߵ����
    /// </summary>
    public void MythTemperBlueAuto()
    {
        /*StopCoroutine(nameof(LoopDisplayLine));
        for (int i = 0; i < List_SlotLineItem.Count; i++)
        {
            _LineItemPool.Recycle(List_SlotLineItem[i].gameObject);
        }
        List_SlotLineItem.Clear();*/
    }

    private void BlueWormDishClip()
    {
        _BlueWormDish = new ReliefDish();
        _BlueWormDish.Clip("LineItemPool", BlueViolin.transform);
        _BlueWormDish.Weakly = BlueWorm;
    }

}
