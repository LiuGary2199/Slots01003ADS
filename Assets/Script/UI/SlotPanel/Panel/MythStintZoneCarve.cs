using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MythStintZoneCarve : VaryUICajun
{
[UnityEngine.Serialization.FormerlySerializedAs("CardParent")]    public GameObject ZoneViolin;
[UnityEngine.Serialization.FormerlySerializedAs("CardItem")]    public GameObject ZoneWorm;
[UnityEngine.Serialization.FormerlySerializedAs("Button_Close")]    public Button Pueblo_Adept;

    private ReliefDish _ZoneDish;
    private List<MythZoneWorm> Stay_MythZoneExcel;

    protected override void Awake()
    {
        base.Awake();
        StarkDishClip();
        Stay_MythZoneExcel = new List<MythZoneWorm>();
        Pueblo_Adept.onClick.AddListener(()=> {
            AdeptUIHoof(nameof(MythStintZoneCarve));
        });
    }

    public override void Display()
    {
        base.Display();
        WeftSpineDepict.VasCerebral().RapeSpine("1015");
        //SlotMiniDataManager.GetInstance().ChangeSlotCardRewardCache(2, true);
        OrientZoneWorm();

    }

    private void StarkDishClip()
    {
        _ZoneDish = new ReliefDish();
        _ZoneDish.Clip("BounsItemPool", ZoneViolin.transform);
        _ZoneDish.Weakly = ZoneWorm;
    }

    public void OrientZoneWorm()
    {
        for (int i = 0; i < Stay_MythZoneExcel.Count; i++)
        {
            _ZoneDish.Persian(Stay_MythZoneExcel[i].gameObject);
        }
        Stay_MythZoneExcel.Clear();
        var data = SlotMiniDataManager.VasCerebral().GetSlotCardData();
        for (int i = 0; i < data.Count; i++)
        {
            var obj = _ZoneDish.Vas();
            obj.transform.localScale = Vector3.one * 0.85f;
            MythZoneWorm item = obj.GetComponent<MythZoneWorm>();
            item.YewMythZoneWormToss(i,data[i].IsLock,data[i].IsHaveReward,data[i].Cash);
            Stay_MythZoneExcel.Add(item);
        }
    }

}
