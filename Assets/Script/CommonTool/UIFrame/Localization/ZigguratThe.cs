/*
 * 
 * 多语言
 * 
 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZigguratThe 
{
    public static ZigguratThe _Victorian;
    //语言翻译的缓存集合
    private Dictionary<string, string> _IllZigguratTribe;

    private ZigguratThe()
    {
        _IllZigguratTribe = new Dictionary<string, string>();
        //初始化语言缓存集合
        ClipZigguratTribe();
    }

    /// <summary>
    /// 获取实例
    /// </summary>
    /// <returns></returns>
    public static ZigguratThe VasCerebral()
    {
        if (_Victorian == null)
        {
            _Victorian = new ZigguratThe();
        }
        return _Victorian;
    }

    /// <summary>
    /// 得到显示文本信息
    /// </summary>
    /// <param name="lauguageId">语言id</param>
    /// <returns></returns>
    public string LowaFirm(string lauguageId)
    {
        string strQueryResult = string.Empty;
        if (string.IsNullOrEmpty(lauguageId)) return null;
        //查询处理
        if(_IllZigguratTribe!=null && _IllZigguratTribe.Count >= 1)
        {
            _IllZigguratTribe.TryGetValue(lauguageId, out strQueryResult);
            if (!string.IsNullOrEmpty(strQueryResult))
            {
                return strQueryResult;
            }
        }
        Debug.Log(GetType() + "/ShowText()/ Query is Null!  Parameter lauguageID: " + lauguageId);
        return null;
    }

    /// <summary>
    /// 初始化语言缓存集合
    /// </summary>
    private void ClipZigguratTribe()
    {
        //LauguageJSONConfig_En
        //LauguageJSONConfig
        ILegacyMortise config = new LegacyMortiseDyGaze("LauguageJSONConfig");
        if (config != null)
        {
            _IllZigguratTribe = config.SixEinkorn;
        }
    }
}
