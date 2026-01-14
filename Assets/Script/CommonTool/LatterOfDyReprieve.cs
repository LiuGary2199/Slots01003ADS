using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary> i2插件换图经常出问题 用这个脚本代替 </summary>
public class LatterOfDyReprieve : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("English")]    public Sprite Eternal; //英语
[UnityEngine.Serialization.FormerlySerializedAs("Portuguese")]    public Sprite Specialist; //巴西
[UnityEngine.Serialization.FormerlySerializedAs("Russian")]    public Sprite Woodcut; //俄语
[UnityEngine.Serialization.FormerlySerializedAs("Arabic")]    public Sprite Elliot; //阿拉伯
[UnityEngine.Serialization.FormerlySerializedAs("Japanese")]    public Sprite Aviation; //日语
[UnityEngine.Serialization.FormerlySerializedAs("Indonesian")]    public Sprite Noticeable; //印度尼西亚语


    private void Awake()
    {
        Image Ui = GetComponent<Image>();
        string Language = I2.Loc.LocalizationManager.CurrentLanguage;
        try
        {
            switch (Language)
            {
                case "English":
                    Ui.sprite = Eternal;
                    break;
                case "Portuguese (Brazil)":
                    Ui.sprite = Specialist;
                    break;
                case "Russian":
                    Ui.sprite = Woodcut;
                    break;
                case "Arabic":
                    Ui.sprite = Elliot;
                    break;
                case "Japanese":
                    Ui.sprite = Aviation;
                    break;
                case "Indonesian":
                    Ui.sprite = Noticeable;
                    break;
                default:
                    Ui.sprite = Eternal;
                    break;
            }
        }
        catch (System.Exception e)
        {
            Ui.sprite = Eternal;
        }
    }
}
