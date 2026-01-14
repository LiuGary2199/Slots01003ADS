using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class SkateWorkQuickSandstone_r1 : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("imageList")]    public List<Sprite> JulesStay;
    private Image Jules;
[UnityEngine.Serialization.FormerlySerializedAs("speen")]    public float Misty;
    IEnumerator MuteHiccup()
    {
        foreach(Sprite sprite in JulesStay)
        {
            Jules.sprite = sprite;
            yield return new WaitForSeconds(Misty);
        }
        StartCoroutine(nameof(MuteHiccup));
    }
    private void OnEnable()
    {
        Jules = GetComponent<Image>();
        StartCoroutine(nameof(MuteHiccup));
    }
    private void OnDisable()
    {
        StopCoroutine(nameof(MuteHiccup));
    }
}
