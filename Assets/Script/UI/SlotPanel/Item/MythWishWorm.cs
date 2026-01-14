using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Spine.Unity;

/// <summary> 记录物品信息 刷新对应UI </summary>
public class MythWishWorm : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("ItemSpriteIndex")]    public int WormIndigoReign;
[UnityEngine.Serialization.FormerlySerializedAs("ItemIndex")]    public int WormReign;
[UnityEngine.Serialization.FormerlySerializedAs("ItemType")]    public string WormCold;
[UnityEngine.Serialization.FormerlySerializedAs("Icon")]    public Image Dish;
[UnityEngine.Serialization.FormerlySerializedAs("WoManIcon")]    //竖排三个混子的图
    public Image WoDieDish;
[UnityEngine.Serialization.FormerlySerializedAs("WoMainTwoIcon")]    public Image ItHookTwoDish;
[UnityEngine.Serialization.FormerlySerializedAs("ItemMask")]    public GameObject WormHeel;
[UnityEngine.Serialization.FormerlySerializedAs("ItemFx")]    public GameObject WormFx;
[UnityEngine.Serialization.FormerlySerializedAs("Bonues")]    public GameObject Torrid;
[UnityEngine.Serialization.FormerlySerializedAs("ItemSpineArray")]
    public SkeletonGraphic[] WormBrickFlush;
[UnityEngine.Serialization.FormerlySerializedAs("RealSlotGameRowItem")]
    public MythWishWorm[] MassMythWishOreWorm;
[UnityEngine.Serialization.FormerlySerializedAs("IsThreeWild")]
    public bool MeSillyScan;
    private bool MeAsiaDish;
    private bool MeRagStark;
[UnityEngine.Serialization.FormerlySerializedAs("_wildIndex")]
    public int _ClamReign;
    public void Clip(int index, string type, int itemIdnex = -1)
    {
        DishBrickAuto();
        MeRagStark = index == 10;
        WormCold = type;
        WormReign = itemIdnex;
        MeSillyScan = false;
        WormIndigoReign = index;
        MeAsiaDish = true;
        _ClamReign = 0;
        WormHeel.SetActive(false);
        Dish.gameObject.SetActive(true);
        WormFx.SetActive(false);
        WoDieDish.gameObject.SetActive(false);
        ItHookTwoDish.gameObject.SetActive(false);
        Dish.sprite = HatchMortise.Instance.VasWormIndigo(index);
    }
    /// <summary>
    /// 初始化竖排,wildIndex  2 两个混子，3 三个混子
    /// </summary>
    public void ClipSillyScan(int index, string type, int wildIndex)
    {
        DishBrickAuto();
        WormCold = type;
        MeRagStark = index == 10;
        MeSillyScan = true;
        _ClamReign = wildIndex;
        WormIndigoReign = index;
        WormHeel.SetActive(false);
        MeAsiaDish = false;
        Dish.gameObject.SetActive(false);
        WormFx.gameObject.SetActive(false);
        WoDieDish.gameObject.SetActive(wildIndex == 3);
        ItHookTwoDish.gameObject.SetActive(wildIndex == 2);
    }

    /// <summary>
    /// 是否开启Icon
    /// </summary>
    public void LowaDish(bool isOpen, bool isThree)
    {
        MeSillyScan = isThree;
        MeAsiaDish = isOpen;
        Dish.gameObject.SetActive(isOpen);
    }

    /// <summary>
    /// 假动画icon初始化
    /// </summary>
    public void IncaLowaDishClip()
    {
        if (MeSillyScan && WormCold == "wild")
        {
            return;
        }
        Dish.gameObject.SetActive(true);
    }

    //关闭icon
    public void AutoDish(int index, string type) //隐藏假动画图标 同时让真假图标一致 方便下次动画视觉连贯性
    {
        WormIndigoReign = index;
        WormCold = type;
        Dish.sprite = HatchMortise.Instance.VasWormIndigo(index);
        Dish.gameObject.SetActive(false);
    }

    //mask设置
    public void DishHeelLowa(bool isOpenMask)
    {
        //ItemMask.SetActive(isOpenMask);
        WormFx.gameObject.SetActive(!isOpenMask);
    }

    /// <summary>
    /// spin动画播放
    /// </summary>
    /// <param name="isShow"></param>
    public void DishBrickLowa(bool isShow)
    {
        if (isShow)
        {
            int index = WormIndigoReign;
            if (MeSillyScan)
            {
                WormFx.gameObject.SetActive(false);
                for (int i = 0; i < MassMythWishOreWorm.Length; i++)
                {
                    if (MassMythWishOreWorm[i].MeLowaScan())
                    {
                        MassMythWishOreWorm[i].ScanBrickWork();
                    }
                }
            }
            else
            {
                WorkBrickDyReign(index);
                //ItemFx.gameObject.SetActive(true);
            }
        }
        else
        {
            DishBrickAuto();
        }
        //skeletonAnimation.AnimationState.SetAnimation(1, expressionAnim, false);

    }

    //是否为三行混子
    public bool MeLowaScan()
    {
        return Dish.gameObject.activeInHierarchy || WoDieDish.gameObject.activeInHierarchy || ItHookTwoDish.gameObject.activeInHierarchy;
    }

    /// <summary>
    /// 混子的spine播放
    /// </summary>
    /// <param name="itemIndex"></param>
    public void ScanBrickWork()
    {
        if (_ClamReign != 3 && _ClamReign != 2)
            return;
        int index = _ClamReign == 3 ? 11 : 12;
        WorkBrickDyReign(index);
    }


    //通过index播放spine
    private void WorkBrickDyReign(int index)
    {
        WormBrickFlush[index].gameObject.SetActive(true);
        WormBrickFlush[index].AnimationState.SetAnimation(0, "animation", true);
        Dish.gameObject.SetActive(false);
    }

    public void DishBrickAuto()
    {
        for (int i = 0; i < WormBrickFlush.Length; i++)
        {
            WormBrickFlush[i].gameObject.SetActive(false);
        }
        Dish.gameObject.SetActive(MeAsiaDish);
        WoDieDish.gameObject.SetActive(_ClamReign == 3);
        ItHookTwoDish.gameObject.SetActive(_ClamReign == 2);
    }

    public void IsotopeBrickWork()
    {
        RaiseThe.VasCerebral().WorkHammer(RaiseCold.UIMusic.Sound_Scatter_Get);
        WorkBrickDyReign(9);
        StartCoroutine(nameof(ArenaIsotopeHerd));
    }

    public void WorkStarkDishRagHerd()
    {
        RaiseThe.VasCerebral().WorkHammer(RaiseCold.UIMusic.Sound_Bonus_Special);
        WorkBrickDyReign(10);
        StartCoroutine(nameof(ArenaRagHerd));
    }

    IEnumerator ArenaRagHerd()
    {
        yield return new WaitForSeconds(2f);
        SandstoneDeplorable.WhigGushHawk(Torrid, 1, transform, StarkCarvePart.Instance.StarkFortyViolin.transform, () =>
        {
            WormBrickFlush[10].gameObject.SetActive(false);
            Dish.gameObject.SetActive(true);
        });

        yield return new WaitForSeconds(1f);
        Debug.Log("===========================      ");
        //SlotDataManager.instance.ChangeBonusUpdate();
    }

    IEnumerator ArenaIsotopeHerd()
    {
        yield return new WaitForSeconds(2f);
        WormBrickFlush[9].gameObject.SetActive(false);
        Dish.gameObject.SetActive(true);
    }
}
