using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class HeelRelieve : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("mask")]    public RectTransform Loft;
[UnityEngine.Serialization.FormerlySerializedAs("mypageview")]    public TapeIdea Graduation;
    private void Awake()
    {
        Graduation.HeTapeLatter = Capitalism;
    }

    void Capitalism(int index)
    {
        if (index >= this.transform.childCount) return;
        Vector3 pos= this.transform.GetChild(index).GetComponent<RectTransform>().position;
        Loft.GetComponent<RectTransform>().position = pos;
    }
}
