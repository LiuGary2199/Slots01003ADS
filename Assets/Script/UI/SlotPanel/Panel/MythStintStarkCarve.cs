using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MythStintStarkCarve : VaryUICajun
{
[UnityEngine.Serialization.FormerlySerializedAs("BounsParent")]    public GameObject FoundViolin;
[UnityEngine.Serialization.FormerlySerializedAs("BounsItem")]    public GameObject FoundWorm;
[UnityEngine.Serialization.FormerlySerializedAs("Content")]    public RectTransform Bluntly;
[UnityEngine.Serialization.FormerlySerializedAs("Text_Time")]    public Text Firm_Wish;
[UnityEngine.Serialization.FormerlySerializedAs("CloseButton")]    public Button AdeptPueblo;

    private ReliefDish _StarkDish;
    private List<MythStarkWorm> Stay_MythStarkWorm;

    protected override void Awake()
    {
        base.Awake();
        ComputeCenterPenal.VasCerebral().Necklace("MiniGameBounusItemUpdate", OnMiniGameBounusItemUpdate);
        ComputeCenterPenal.VasCerebral().Necklace("LuckyBonusTime", OnLuckyBonusTime);
        Stay_MythStarkWorm = new List<MythStarkWorm>();
        AdeptPueblo.onClick.AddListener(()=> {
            AdeptUIHoof(nameof(MythStintStarkCarve));
        });
    }

    public override void Display()
    {
        base.Display();
        WeftSpineDepict.VasCerebral().RapeSpine("1017");
    }

    private void Start()
    {
        StarkDishClip();
        OrientStarkWorm();
    }


    private void OnLuckyBonusTime(ComputeCoal obj)
    {
        Firm_Wish.text = obj.CauseIndium;
    }

    private void OnMiniGameBounusItemUpdate(ComputeCoal obj)
    {
        var data = SlotMiniDataManager.VasCerebral().GetMiniBounsInfo();
        for (int i = 0; i < Stay_MythStarkWorm.Count; i++)
        {
            Stay_MythStarkWorm[i].OnBonusItemUpdate(data[i]);
        }
    }

    private void StarkDishClip()
    {
        _StarkDish = new ReliefDish();
        _StarkDish.Clip("BounsItemPool", FoundViolin.transform);
        _StarkDish.Weakly = FoundWorm;
    }

    private float[] HotX= new float[] { 170,490, 490, 170 };
    private void OrientStarkWorm()
    {
        var data = SlotMiniDataManager.VasCerebral().GetMiniBounsInfo();
        Bluntly.sizeDelta = new Vector2(Bluntly.sizeDelta.x,data.Count/2f * 320);
        int index = 0;
        for (int i = 0; i < data.Count; i++)
        {
            var obj = _StarkDish.Vas();
            Vector3 pos = new Vector3(170,-180);
            if (i != 0)
            {
                int groupIndex = i / 2;
                pos = new Vector3(HotX[index], -180 - groupIndex * 300);
            }
            obj.transform.localPosition = new Vector3(pos.x, pos.y, 0);
            var bonus = data[i];
            //���ң��Ƿ���ȡ���Ƿ��棬index��0Ϊfalse��1Ϊtrue��
            MythStarkWorm item =  obj.GetComponent<MythStarkWorm>();
            item.YewStarkWorm(bonus,i, index);
            index++;
            if (index >= 4)
            {
                index = 0;
            }
            Stay_MythStarkWorm.Add(item);
        }
    }
}
