using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StarkWorm : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("BonusText")]    public Text StarkFirm;
    

    public void YewStarkFirm(int num = 0)
    {
        StarkFirm.gameObject.SetActive(true);
        StarkFirm.text = num.ToString();
    }

    public void AdeptStarkFirm()
    {
        StarkFirm.gameObject.SetActive(false);
    }
}
