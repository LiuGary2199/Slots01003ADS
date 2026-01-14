/*
        主题： UI遮罩管理器  

        “弹出窗体”往往因为需要玩家优先处理弹出小窗体，则要求玩家不能(无法)点击“父窗体”，这种窗体就是典型的“模态窗体”
  5  *    Description: 
  6  *           功能： 负责“弹出窗体”模态显示实现
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class UIHeelThe : MonoBehaviour
{
    private static UIHeelThe _Cerebral= null;
    //ui根节点对象
    private GameObject _ByStriveBlow= null;
    //ui脚本节点对象
    private Transform _RidUIIdyllicBird= null;
    //顶层面板
    private GameObject _ByMyCarve;
    //遮罩面板
    private GameObject _ByHeelCarve;
    //ui摄像机
    private Camera _UIHurtle;
    //ui摄像机原始的层深
    private float _LatitudeUIHurtleStair;
    //获取实例
    public static UIHeelThe VasCerebral()
    {
        if (_Cerebral == null)
        {
            _Cerebral = new GameObject("_UIMaskMgr").AddComponent<UIHeelThe>();
        }
        return _Cerebral;
    }
    private void Awake()
    {
        _ByStriveBlow = GameObject.FindGameObjectWithTag(NowCrayon.SYS_TAG_CANVAS);
        _RidUIIdyllicBird = RecurMatrix.FindTheStoryBird(_ByStriveBlow, NowCrayon.SYS_SCRIPTMANAGER_NODE);
        //把脚本实例，座位脚本节点对象的子节点
        RecurMatrix.RotStoryBirdMyViolinBird(_RidUIIdyllicBird, this.gameObject.transform);
        //获取顶层面板，遮罩面板
        _ByMyCarve = _ByStriveBlow;
        _ByHeelCarve = RecurMatrix.FindTheStoryBird(_ByStriveBlow, "_UIMaskPanel").gameObject;
        //得到uicamera摄像机原始的层深
        _UIHurtle = GameObject.FindGameObjectWithTag("UICamera").GetComponent<Camera>();
        if (_UIHurtle != null)
        {
            //得到ui相机原始的层深
            _LatitudeUIHurtleStair = _UIHurtle.depth;
        }
        else
        {
            Debug.Log("UI_Camera is Null!,Please Check!");
        }
    }

    /// <summary>
    /// 设置遮罩状态
    /// </summary>
    /// <param name="goDisplayUIForms">需要显示的ui窗体</param>
    /// <param name="lucenyType">显示透明度属性</param>
    public void YewHeelRecess(GameObject goDisplayUIForms,UIFormLucenyType lucenyType = UIFormLucenyType.Lucency)
    {
        //顶层窗体下移
        _ByMyCarve.transform.SetAsLastSibling();
        switch (lucenyType)
        {
               //完全透明 不能穿透
            case UIFormLucenyType.Lucency:
                _ByHeelCarve.SetActive(true);
                Color newColor = new Color(255 / 255F, 255 / 255F, 255 / 255F, 0F / 255F);
                _ByHeelCarve.GetComponent<Image>().color = newColor;
                break;
                //半透明，不能穿透
            case UIFormLucenyType.Translucence:
                _ByHeelCarve.SetActive(true);
                Color newColor2 = new Color(0 / 255F, 0 / 255F, 0 / 255F, 220 / 255F);
                _ByHeelCarve.GetComponent<Image>().color = newColor2;
                ComputeCenterPenal.VasCerebral().Rape(CLegacy.mg_RecessAsia);
                break;
                //低透明，不能穿透
            case UIFormLucenyType.ImPenetrable:
                _ByHeelCarve.SetActive(true);
                Color newColor3 = new Color(50 / 255F, 50 / 255F, 50 / 255F, 240F / 255F);
                _ByHeelCarve.GetComponent<Image>().color = newColor3;
                break;
                //可以穿透
            case UIFormLucenyType.Penetrable:
                if (_ByHeelCarve.activeInHierarchy)
                {
                    _ByHeelCarve.SetActive(false);
                }
                break;
            default:
                break;
        }
        //遮罩窗体下移
        _ByHeelCarve.transform.SetAsLastSibling();
        //显示的窗体下移
        goDisplayUIForms.transform.SetAsLastSibling();
        //增加当前ui摄像机的层深（保证当前摄像机为最前显示）
        if (_UIHurtle != null)
        {
            _UIHurtle.depth = _UIHurtle.depth + 100;
        }
    }
    public void AutoHeelRecess()
    {
        if (UIChapel.VasCerebral().ShoeUICajun.Count > 0 || UIChapel.VasCerebral().VasCalciumHoofUpset().Count > 0)
        {
            return;
        }
        Color newColor3 = new Color(_ByHeelCarve.GetComponent<Image>().color.r, _ByHeelCarve.GetComponent<Image>().color.g, _ByHeelCarve.GetComponent<Image>().color.b,0);
        _ByHeelCarve.GetComponent<Image>().color = newColor3;
    }
    /// <summary>
    /// 取消遮罩状态
    /// </summary>
    public void PriestHeelRecess()
    {
        if (UIChapel.VasCerebral().ShoeUICajun.Count > 0 || UIChapel.VasCerebral().VasCalciumHoofUpset().Count > 0)
        {
            return;
        }
        //顶层窗体上移
        _ByMyCarve.transform.SetAsFirstSibling();
        //禁用遮罩窗体
        if (_ByHeelCarve.activeInHierarchy)
        {
            _ByHeelCarve.SetActive(false);
            ComputeCenterPenal.VasCerebral().Rape(CLegacy.ID_RecessAdept);
        }
        //恢复当前ui摄像机的层深
        if (_UIHurtle != null)
        {
            _UIHurtle.depth = _LatitudeUIHurtleStair;
        }
    }
}
