using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
public class SkateRagDepict : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("OvoImage")]    public GameObject AieQuick;
[UnityEngine.Serialization.FormerlySerializedAs("seq1")]    public Sequence The1;
[UnityEngine.Serialization.FormerlySerializedAs("seq2")]    public Sequence The2;
[UnityEngine.Serialization.FormerlySerializedAs("RewardSprites")]    public List<Sprite> TemperSection;
    int type;
[UnityEngine.Serialization.FormerlySerializedAs("Btn")]    public Button Jar;


    public void FitRough()
    {
        transform.DOPause();
        The1.Pause();
        The2.Pause();
    }
    public void FitBreach()
    {
        transform.DOPlay();
        The1.Play();
        The2.Play();
    }
    public void ThrustHiccup()
    {
        ShipCoalMortise.YewIndium(CLegacy.Up_DecideTemper, "SkateRagDepict");
        AieQuick.SetActive(false);
        StartCoroutine(DownJapanTemperCarve());
    }



    IEnumerator DownJapanTemperCarve()
    {
        yield return new WaitForSeconds(0.4f);
        transform.DOKill();
        GetComponent<RectTransform>().DOKill();
        Destroy(gameObject);
    }

    public void RagGushHiccup()
    {
        The1 = DOTween.Sequence();
        The2 = DOTween.Sequence();
        int leftOrRight = Random.Range(0, 2);
        if (leftOrRight == 0)
        {
            transform.localPosition = new Vector3(-450f, 0, 0);
            The1.Append(transform.DOLocalMoveY(150f + Random.Range(-50f, 50f), 2.5f).SetEase(Ease.InSine));
            The1.Append(transform.DOLocalMoveY(0, 2.5f).SetEase(Ease.InSine));
            The1.SetLoops(-1);
            The1.Play();

            The2.Append(transform.DOScale(1.1f, 0.5f).SetEase(Ease.Linear));
            The2.Append(transform.DOScale(1f, 0.5f).SetEase(Ease.Linear));
            The2.SetLoops(-1);
            The2.Play();
            transform.DOLocalMoveX(450, 10f).SetEase(Ease.Linear).OnComplete(() =>
            {
                The1.Kill();
                The2.Kill();
                transform.DOKill();
                GetComponent<RectTransform>().DOKill();
                Destroy(gameObject);
            });
        }
        else
        {
            transform.localPosition = new Vector3(450, 0, 0);
            The1.Append(transform.DOLocalMoveY(150f + Random.Range(-50f, 50f), 2.5f).SetEase(Ease.InSine));
            The1.Append(transform.DOLocalMoveY(0, 2.5f).SetEase(Ease.InSine));
            The1.SetLoops(-1);
            The1.Play();

            The2.Append(transform.DOScale(1.1f, 0.5f).SetEase(Ease.Linear));
            The2.Append(transform.DOScale(1f, 0.5f).SetEase(Ease.Linear));
            The2.SetLoops(-1);
            The2.Play();
            transform.DOLocalMoveX(-450, 10f).SetEase(Ease.Linear).OnComplete(() =>
            {
                The1.Kill();
                The2.Kill();
                transform.DOKill();
                GetComponent<RectTransform>().DOKill();
                Destroy(gameObject);
            });
        }
    }

    void Start()
    {
        Jar.onClick.AddListener(ThrustHiccup);
        RagGushHiccup();
    }
    public void RagClip()
    {
        /*ShipCoalMortise.SetInt(CLegacy.sv_SecondaryRewardType, 1);
        
        type = ItemManager.Instance.GetSecondaryReward();*/
        ShipCoalMortise.YewLag("SecondaryReward", type);
        for (int i = 0; i < TemperSection.Count; i++)
        {
            AieQuick.GetComponent<Image>().SetNativeSize();
        }
    }
}