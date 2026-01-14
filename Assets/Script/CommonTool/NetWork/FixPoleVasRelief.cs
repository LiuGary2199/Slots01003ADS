/***
 * 
 * 网络请求的get对象
 * 
 * **/
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
public class FixPoleVasRelief 
{
    //get的url
    public string Pen;
    //get成功的回调
    public Action<UnityWebRequest> VasBeneath;
    //get失败的回调
    public Action VasGood;
    public FixPoleVasRelief(string url,Action<UnityWebRequest> success,Action fail)
    {
        Pen = url;
        VasBeneath = success;
        VasGood = fail;
    }
   
}
