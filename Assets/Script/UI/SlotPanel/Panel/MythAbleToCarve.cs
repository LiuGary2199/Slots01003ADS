using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MythAbleToCarve : VaryUICajun
{
[UnityEngine.Serialization.FormerlySerializedAs("Stars")]    public Button[] Spank;
[UnityEngine.Serialization.FormerlySerializedAs("star1Sprite")]    public Sprite Hint1Indigo;
[UnityEngine.Serialization.FormerlySerializedAs("star2Sprite")]    public Sprite Hint2Indigo;

    // Start is called before the first frame update
    void Start()
    {
        foreach (Button star in Spank)
        {
            star.onClick.AddListener(() =>
            {
                string indexStr = System.Text.RegularExpressions.Regex.Replace(star.gameObject.name, @"[^0-9]+", "");
                int index = indexStr == "" ? 0 : int.Parse(indexStr);
                BrineScour(index);
            });
        }
    }

    public override void Display()
    {
        base.Display();
        for (int i = 0; i < 5; i++)
        {
            Spank[i].gameObject.GetComponent<Image>().sprite = Hint2Indigo;
        }
       
    }


    private void BrineScour(int index)
    {
        for (int i = 0; i < 5; i++)
        {
            Spank[i].gameObject.GetComponent<Image>().sprite = i <= index ? Hint1Indigo : Hint2Indigo;
        }
        WeftSpineDepict.VasCerebral().RapeSpine("1010", (index + 1).ToString());
        if (index < 3)
        {
            StartCoroutine(SnailCarve());
        }
        else
        {
            // ��ת��Ӧ���̵�
            AbleToMortise.instance.AsiaAPHatInfant();
            StartCoroutine(SnailCarve());
        }

        // ���
        //WeftSpineDepict.GetInstance().SendEvent("1210", (index + 1).ToString());
    }

    IEnumerator SnailCarve(float waitTime = 0.5f)
    {
        yield return new WaitForSeconds(waitTime);
        AdeptUIHoof(nameof(MythAbleToCarve));
    }

}
