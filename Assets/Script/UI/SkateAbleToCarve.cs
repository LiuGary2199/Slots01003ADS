using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkateAbleToCarve : VaryUICajun
{
[UnityEngine.Serialization.FormerlySerializedAs("Stars")]    public Button[] Spank;
[UnityEngine.Serialization.FormerlySerializedAs("star1Sprite")]    public Sprite Hint1Indigo;
[UnityEngine.Serialization.FormerlySerializedAs("star2Sprite")]    public Sprite Hint2Indigo;
[UnityEngine.Serialization.FormerlySerializedAs("CloseBtn")]    public Button AdeptJar;

    // Start is called before the first frame update
    void Start()
    {
        foreach (Button star in Spank)
        {
            star.onClick.AddListener(() =>
            {
                string indexStr = System.Text.RegularExpressions.Regex.Replace(star.gameObject.name, @"[^0-9]+", "");
                int index = indexStr == "" ? 0 : int.Parse(indexStr);
                BrineScour(index - 1);
                
            });
        }

        AdeptJar.onClick.AddListener(() =>
        {
            AdeptUIHoof(GetType().Name);
        });
    }

    public override void Display()
    {
        base.Display();
        WeftSpineDepict.VasCerebral().RapeSpine("1020");
        AdeptJar.gameObject.SetActive(false);
        for (int i = 0; i < 5; i++)
        {
            Spank[i].gameObject.GetComponent<Image>().sprite = Hint2Indigo;
        }
        StartCoroutine(RelieveJar());

    }


    private void BrineScour(int index)
    {
        for (int i = 0; i < 5; i++)
        {
            Spank[i].gameObject.GetComponent<Image>().sprite = i <= index ? Hint1Indigo : Hint2Indigo;
        }
        WeftSpineDepict.VasCerebral().RapeSpine("1301", (index + 1).ToString());
        if (index < 3)
        {
            StartCoroutine(SnailCarve());
        }
        else
        {
            // 跳转到应用商店
            AbleToMortise.instance.AsiaAPHatInfant();
            StartCoroutine(SnailCarve());
        }

        // 打点
        //WeftSpineDepict.GetInstance().SendEvent("1210", (index + 1).ToString());
    }

    IEnumerator RelieveJar(float waitTime = 2.0f)
    {
        yield return new WaitForSeconds(waitTime);
        AdeptJar.gameObject.SetActive(true);
    }

    IEnumerator SnailCarve(float waitTime = 0.5f)
    {
        yield return new WaitForSeconds(waitTime);
        AdeptUIHoof(GetType().Name);
    }
}
