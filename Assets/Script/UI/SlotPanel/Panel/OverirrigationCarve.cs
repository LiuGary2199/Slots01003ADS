using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OverirrigationCarve : VaryUICajun
{
[UnityEngine.Serialization.FormerlySerializedAs("Button_Close")]    public Button Pueblo_Adept;
    protected override void Awake()
    {
        base.Awake();
        Pueblo_Adept.onClick.AddListener(()=> {
            AdeptUIHoof(nameof(OverirrigationCarve));
        });
    }
}
