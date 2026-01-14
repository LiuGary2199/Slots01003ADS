/**
 * 
 * 支持上下滑动的scroll view
 * 
 * **/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class DigestIdea : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("itemCell")]    //预支单体
    public Worm BellLust;
[UnityEngine.Serialization.FormerlySerializedAs("scrollRect")]    //scrollview
    public ScrollRect FungusCost;
[UnityEngine.Serialization.FormerlySerializedAs("content")]
    //content
    public RectTransform Coating;
[UnityEngine.Serialization.FormerlySerializedAs("spacing")]    //间隔
    public float Grapple= 10;
[UnityEngine.Serialization.FormerlySerializedAs("totalWidth")]    //总的宽
    public float ItalyBiome;
[UnityEngine.Serialization.FormerlySerializedAs("totalHeight")]    //总的高
    public float ItalyAppeal;
[UnityEngine.Serialization.FormerlySerializedAs("visibleCount")]    //可见的数量
    public int BillionBasin;
[UnityEngine.Serialization.FormerlySerializedAs("isClac")]    //初始数据完成是否检测计算
    public bool UpMesh= false;
[UnityEngine.Serialization.FormerlySerializedAs("startIndex")]    //开始的索引
    public int AssetReign;
[UnityEngine.Serialization.FormerlySerializedAs("lastIndex")]    //结尾的索引
    public int DrumReign;
[UnityEngine.Serialization.FormerlySerializedAs("itemHeight")]    //item的高
    public float BellAppeal= 50;
[UnityEngine.Serialization.FormerlySerializedAs("itemList")]
    //缓存的itemlist
    public List<Worm> BellStay;
[UnityEngine.Serialization.FormerlySerializedAs("visibleList")]    //可见的itemList
    public List<Worm> BillionStay;
[UnityEngine.Serialization.FormerlySerializedAs("allList")]    //总共的dataList
    public List<int> EkaStay;

    void Start()
    {
        ItalyAppeal = this.GetComponent<RectTransform>().sizeDelta.y;
        ItalyBiome = this.GetComponent<RectTransform>().sizeDelta.x;
        Coating = FungusCost.content;
        ClipCoal();

    }
    //初始化
    public void ClipCoal()
    {
        BillionBasin = Mathf.CeilToInt(ItalyAppeal / BlueAppeal) + 1;
        for (int i = 0; i < BillionBasin; i++)
        {
            this.RotWorm();
        }
        AssetReign = 0;
        DrumReign = 0;
        List<int> numberList = new List<int>();
        //数据长度
        int dataLength = 20;
        for (int i = 0; i < dataLength; i++)
        {
            numberList.Add(i);
        }
        YewCoal(numberList);
    }
    //设置数据
    void YewCoal(List<int> list)
    {
        EkaStay = list;
        AssetReign = 0;
        if (CoalBasin <= BillionBasin)
        {
            DrumReign = CoalBasin;
        }
        else
        {
            DrumReign = BillionBasin - 1;
        }
        //Debug.Log("ooooooooo"+lastIndex);
        for (int i = AssetReign; i < DrumReign; i++)
        {
            Worm obj = LeoWorm();
            if (obj == null)
            {
                Debug.Log("获取item为空");
            }
            else
            {
                obj.gameObject.name = i.ToString();

                obj.gameObject.SetActive(true);
                obj.transform.localPosition = new Vector3(0, -i * BlueAppeal, 0);
                BillionStay.Add(obj);
                UnlikeWorm(i, obj);
            }

        }
        Coating.sizeDelta = new Vector2(ItalyBiome, CoalBasin * BlueAppeal - Grapple);
        UpMesh = true;
    }
    //更新item
    public void UnlikeWorm(int index, Worm obj)
    {
        int d = EkaStay[index];
        string str = d.ToString();
        obj.name = str;
        //更新数据 todo
    }
    //从itemlist中取出item
    public Worm LeoWorm()
    {
        Worm obj = null;
        if (BellStay.Count > 0)
        {
            obj = BellStay[0];
            obj.gameObject.SetActive(true);
            BellStay.RemoveAt(0);
        }
        else
        {
            Debug.Log("从缓存中取出的是空");
        }
        return obj;
    }
    //item进入itemlist
    public void FondWorm(Worm obj)
    {
        BellStay.Add(obj);
        obj.gameObject.SetActive(false);
    }
    public int CoalBasin    {
        get
        {
            return EkaStay.Count;
        }
    }
    //每一行的高
    public float BlueAppeal    {
        get
        {
            return BellAppeal + Grapple;
        }
    }
    //添加item到缓存列表中
    public void RotWorm()
    {
        GameObject obj = Instantiate(BellLust.gameObject);
        obj.transform.SetParent(Coating);
        RectTransform Ling= obj.GetComponent<RectTransform>();
        Ling.anchorMin = new Vector2(0.5f, 1);
        Ling.anchorMax = new Vector2(0.5f, 1);
        Ling.pivot = new Vector2(0.5f, 1);
        obj.SetActive(false);
        obj.transform.localScale = Vector3.one;
        Worm o = obj.GetComponent<Worm>();
        BellStay.Add(o);
    }



    void Update()
    {
        if (UpMesh)
        {
            Digest();
        }
    }
    /// <summary>
    /// 计算滑动支持上下滑动
    /// </summary>
    void Digest()
    {
        float vy = Coating.anchoredPosition.y;
        float rollUpTop = (AssetReign + 1) * BlueAppeal;
        float rollUnderTop = AssetReign * BlueAppeal;

        if (vy > rollUpTop && DrumReign < CoalBasin)
        {
            //上边界移除
            if (BillionStay.Count > 0)
            {
                Worm obj = BillionStay[0];
                BillionStay.RemoveAt(0);
                FondWorm(obj);
            }
            AssetReign++;
        }
        float rollUpBottom = (DrumReign - 1) * BlueAppeal - Grapple;
        if (vy < rollUpBottom - ItalyAppeal && AssetReign > 0)
        {
            //下边界减少
            DrumReign--;
            if (BillionStay.Count > 0)
            {
                Worm obj = BillionStay[BillionStay.Count - 1];
                BillionStay.RemoveAt(BillionStay.Count - 1);
                FondWorm(obj);
            }

        }
        float rollUnderBottom = DrumReign * BlueAppeal - Grapple;
        if (vy > rollUnderBottom - ItalyAppeal && DrumReign < CoalBasin)
        {
            //Debug.Log("下边界增加"+vy);
            //下边界增加
            Worm go = LeoWorm();
            BillionStay.Add(go);
            go.transform.localPosition = new Vector3(0, -DrumReign * BlueAppeal);
            UnlikeWorm(DrumReign, go);
            DrumReign++;
        }


        if (vy < rollUnderTop && AssetReign > 0)
        {
            //Debug.Log("上边界增加"+vy);
            //上边界增加
            AssetReign--;
            Worm go = LeoWorm();
            BillionStay.Insert(0, go);
            UnlikeWorm(AssetReign, go);
            go.transform.localPosition = new Vector3(0, -AssetReign * BlueAppeal);
        }

    }
}
