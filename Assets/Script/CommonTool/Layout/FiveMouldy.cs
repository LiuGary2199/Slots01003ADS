using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public enum TargetType
{
    Scene,
    UGUI
}
public enum LayoutType
{
    Sprite_First_Weight,
    Sprite_First_Height,
    Screen_First_Weight,
    Screen_First_Height,
    Bottom,
    Top,
    Left,
    Right
}
public enum RunTime
{
    Awake,
    Start,
    None
}
public class FiveMouldy : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("Target_Type")]    public TargetType Limner_Cold;
[UnityEngine.Serialization.FormerlySerializedAs("Layout_Type")]    public LayoutType Mouldy_Cold;
[UnityEngine.Serialization.FormerlySerializedAs("Run_Time")]    public RunTime Ski_Wish;
[UnityEngine.Serialization.FormerlySerializedAs("Layout_Number")]    public float Mouldy_Liquid;
    private void Awake()
    {
        if (Ski_Wish == RunTime.Awake)
        {
            RibbonHiccup();
        }
    }
    private void Start()
    {
        if (Ski_Wish == RunTime.Start)
        {
            RibbonHiccup();
        }
    }

    public void RibbonHiccup()
    {
        if (Mouldy_Cold == LayoutType.Sprite_First_Weight)
        {
            if (Limner_Cold == TargetType.UGUI)
            {

                float scale = Screen.width / Mouldy_Liquid;
                //GetComponent<RectTransform>().sizeDelta = new Vector2(Screen.width, Screen.width / w * h);
                transform.localScale = new Vector3(scale, scale, scale);
            }
        }
        if (Mouldy_Cold == LayoutType.Screen_First_Weight)
        {
            if (Limner_Cold == TargetType.Scene)
            {
                float scale = VasSystemCoal.VasCerebral().TaxHurtleBiome() / Mouldy_Liquid;
                transform.localScale = transform.localScale * scale;
            }
        }
        
        if (Mouldy_Cold == LayoutType.Bottom)
        {
            if (Limner_Cold == TargetType.Scene)
            {
                float screen_bottom_y = VasSystemCoal.VasCerebral().TaxHurtleAppeal() / -2;
                screen_bottom_y += (Mouldy_Liquid + (VasSystemCoal.VasCerebral().TaxIndigoWavy(gameObject).y / 2f));
                transform.position = new Vector3(transform.position.x, screen_bottom_y, transform.position.y);
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
