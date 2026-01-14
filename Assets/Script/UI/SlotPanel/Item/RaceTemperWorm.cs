using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RaceTemperWorm : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("RewardText")]    public Text TemperFirm;
[UnityEngine.Serialization.FormerlySerializedAs("List_Reward")]    public List<GameObject> Stay_Temper;
    


    public void RaceTemperWormClip(float reward)
    {
        string str = SyntaxNail.MeBluff() ? "" : "$";
        TemperFirm.text =str+ reward.ToString("f2");
        for (int i = 0; i < Stay_Temper.Count; i++)
        {
            Stay_Temper[i].gameObject.SetActive(false);
        }
    }

    public void YewTemperWormCry(int index)
    {
        for (int i = 0; i < Stay_Temper.Count; i++)
        {
            Stay_Temper[i].gameObject.SetActive(i < index);
        }
    }
}
