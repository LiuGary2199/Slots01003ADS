using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class WorkQuickSandstone : MonoBehaviour
{
    [UnityEngine.Serialization.FormerlySerializedAs("imageList")] public List<Sprite> JulesStay;
    private Image Jules;
    [UnityEngine.Serialization.FormerlySerializedAs("speen")] public float Misty;
    IEnumerator MuteHiccup()
    {
        foreach (Sprite sprite in JulesStay)
        {
            Jules.sprite = sprite;
            yield return new WaitForSeconds(Misty);
        }
        StartCoroutine(MuteHiccup());
    }
    private void OnEnable()
    {
        Jules = GetComponent<Image>();
        StartCoroutine(MuteHiccup());
    }
    private void OnDisable()
    {
        StopCoroutine(MuteHiccup());
    }
}
