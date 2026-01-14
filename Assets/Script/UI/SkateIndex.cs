using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkateIndex : VaryUICajun
{
[UnityEngine.Serialization.FormerlySerializedAs("ToastText")]    public Text IndexFirm;

    // Start is called before the first frame update
    

    public override void Display()
    {
        base.Display();

        IndexFirm.text = IndexMortise.VasCerebral().Toss;
        StartCoroutine(nameof(FoulAdeptIndex));
    }

    private IEnumerator FoulAdeptIndex()
    {
        yield return new WaitForSeconds(2);
        AdeptUIHoof(GetType().Name);
    }

}

