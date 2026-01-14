using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleMortise : MonoNighttime<SimpleMortise>
{
    public void NaiveWindSimpleAsia(GameObject obj, string newbieKey, string str)
    {
        if (SyntaxNail.MeBluff())
        {
            return;
        }
        bool isNewbie = ShipCoalMortise.VasMain(newbieKey);
        if (!isNewbie)
        {
            AsiaSimpleCarve(obj, str);
        }
    }


    public void NaiveSimpleAuto(string key)
    {
        if (SyntaxNail.MeBluff())
        {
            return;
        }
        if (!ShipCoalMortise.VasMain(key))
        {
            BefitHeel.instance.AutoBefit();
            ShipCoalMortise.YewMain(key, true);
        }
    }


    public void AsiaSimpleCarve(GameObject obj, string str)
    {
        if (SyntaxNail.MeBluff())
        {
            return;
        }
        BefitHeel.instance.LowaBefit(obj, str);
        BefitHeel.instance.YewKnowSoften(true);
    }
}
