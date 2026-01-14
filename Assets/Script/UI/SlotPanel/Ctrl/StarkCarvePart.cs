using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StarkCarvePart : MonoBehaviour
{
    public static StarkCarvePart Instance;
    [UnityEngine.Serialization.FormerlySerializedAs("BonusSliderParent")] public GameObject StarkVagaryViolin;
    [UnityEngine.Serialization.FormerlySerializedAs("BonusItem")] public GameObject StarkWorm;
    [UnityEngine.Serialization.FormerlySerializedAs("BonusTitleParent")] public GameObject StarkFortyViolin;
    private ReliefDish _StarkDish;
    private List<GameObject> _Stay_StarkWorm;

    private readonly object _Fend = new object();

    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        StarkDishClip();
        _Stay_StarkWorm = new List<GameObject>();
        YewStarkLiquid(SlotDataManager.instance.CurBonusNumber);
        ComputeCenterPenal.VasCerebral().Necklace("SendBonusNumber", OnBonusNumberUpdate);
    }

    private void OnBonusNumberUpdate(ComputeCoal obj)
    {
        lock (_Fend)
        {
            YewStarkLiquid(obj.CauseLag);
        }

    }

    private void YewStarkLiquid(int index)
    {
        int number = index;

        for (int i = 0; i < _Stay_StarkWorm.Count; i++)
        {
            _StarkDish.Persian(_Stay_StarkWorm[i]);
        }
        _Stay_StarkWorm.Clear();

        for (int i = 0; i < index; i++)
        {
            var temp = _StarkDish.Vas();
            temp.transform.localScale = Vector3.one;
            temp.GetComponent<StarkWorm>().AdeptStarkFirm();//SetBonusText(num);
            _Stay_StarkWorm.Add(temp);
        }

        /*StopCoroutine(nameof(ShowBonusText));
        StartCoroutine(nameof(ShowBonusText));*/
        for (int i = 0; i < _Stay_StarkWorm.Count; i++)
        {
            if (i == _Stay_StarkWorm.Count - 1)
            {
                _Stay_StarkWorm[i].GetComponent<StarkWorm>().YewStarkFirm(_Stay_StarkWorm.Count);
            }
            else
            {
                _Stay_StarkWorm[i].GetComponent<StarkWorm>().AdeptStarkFirm();
            }
        }
    }


    IEnumerator LowaStarkFirm()
    {
        yield return new WaitForSeconds(0.1f);
        for (int i = 0; i < _Stay_StarkWorm.Count; i++)
        {
            if (i == _Stay_StarkWorm.Count - 1)
            {
                _Stay_StarkWorm[i].GetComponent<StarkWorm>().YewStarkFirm(_Stay_StarkWorm.Count);
            }
            else
            {
                _Stay_StarkWorm[i].GetComponent<StarkWorm>().AdeptStarkFirm();
            }
        }
    }

    private void StarkDishClip()
    {
        _StarkDish = new ReliefDish();
        _StarkDish.Clip("BonusPool", StarkVagaryViolin.transform);
        _StarkDish.Weakly = StarkWorm;
    }

}
