/**
 * 
 * 网络请求的post对象
 * 
 * ***/
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
public class FixPoleWeftRelief 
{
    //post请求地址
    public string URL;
    //post的数据表单
    public WWWForm Hoof;
    //post成功回调
    public Action<UnityWebRequest> WeftBeneath;
    //post失败回调
    public Action WeftGood;
    public FixPoleWeftRelief(string url,WWWForm  form,Action<UnityWebRequest> success,Action fail)
    {
        URL = url;
        Hoof = form;
        WeftBeneath = success;
        WeftGood = fail;
    }
}
