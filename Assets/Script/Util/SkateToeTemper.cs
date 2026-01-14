using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkateToeTemper : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("Type")]    public int Cold;
[UnityEngine.Serialization.FormerlySerializedAs("RewardList")]    public List<GameObject> TemperStay;


    public void ClipOf(int index)
    {
        Cold = index;
        foreach (var VARIABLE in TemperStay)
        {
            VARIABLE.gameObject.SetActive(false);
        }
        switch (Cold)
        {
            case -1 : TemperStay[0].gameObject.SetActive(true);break;
            case 0 : TemperStay[1].gameObject.SetActive(true);break;
            case 1 : TemperStay[2].gameObject.SetActive(true);break;
            case 2 : 
                //可能需要替换UI
                // RewardList[3].gameObject.SetActive(true);
                // var puzzle  = SOHOShopManager.instance.GetRewardPuzzle();
                // RewardList[3].GetComponent<Image>().sprite = SOHOShopManager.instance.Puzzle_Rewards[int.Parse(puzzle.reward_img)];
                break;
        }
    }
}
