using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkateWishCoalMortise : MonoNighttime<SkateWishCoalMortise>
{
    // 金币
    public double TaxWhig()
    {

        return ShipCoalMortise.VasInjury(CLegacy.Up_WhigCoin);
    }

    public void OldWhig(double gold)
    {
        OldWhig(gold, SkateHookMortise.instance.transform);
    }

    public void OldWhig(double gold, Transform startTransform)
    {
        double oldGold = ShipCoalMortise.VasInjury(CLegacy.Up_WhigCoin);
        ShipCoalMortise.YewInjury(CLegacy.Up_WhigCoin, oldGold + gold);
        if (gold > 0)
        {
            ShipCoalMortise.YewInjury(CLegacy.Up_SubjectiveWhigCold, ShipCoalMortise.VasInjury(CLegacy.Up_SubjectiveWhigCold) + gold);
        }
        ComputeCoal md = new ComputeCoal(oldGold);
        md.CauseFabricate = startTransform;
        ComputeCenterPenal.VasCerebral().Rape(CLegacy.ID_Or_Discuss, md);
    }

    // 现金
    public double TaxBoss()
    {
        return CashOutManager.VasCerebral().Money;
        //return ShipCoalMortise.GetDouble(CLegacy.sv_Token);
    }

    public void OldBoss(double token)
    {
        CashOutManager.VasCerebral().AddMoney((float)token);
        //addToken(token, SkateHookMortise.instance.transform);
    }
    public void OldAvant(double token, Transform startTransform)
    {
        double oldToken = PlayerPrefs.HasKey(CLegacy.Up_Avant) ? double.Parse(ShipCoalMortise.VasIndium(CLegacy.Up_Avant)) : 0;
        double newToken = oldToken + token;
        ShipCoalMortise.YewInjury(CLegacy.Up_Avant, newToken);
        if (token > 0)
        {
            double allToken = ShipCoalMortise.VasInjury(CLegacy.Up_SubjectiveAvant);
            ShipCoalMortise.YewInjury(CLegacy.Up_SubjectiveAvant, allToken + token);
            /*#if SOHOShop
                        SOHOShopManager.instance.AddCash(token);
            #endif*/
        }

        ComputeCoal md = new ComputeCoal(oldToken);
        md.CauseFabricate = startTransform;
        ComputeCenterPenal.VasCerebral().Rape(CLegacy.ID_Or_Ordnance, md);
    }

    //Amazon卡
    public double TaxFrance()
    {
        return ShipCoalMortise.VasInjury(CLegacy.Up_France);
    }

    public void OldFrance(double amazon)
    {
        OldFrance(amazon, SkateHookMortise.instance.transform);
    }
    public void OldFrance(double amazon, Transform startTransform)
    {
        double oldAmazon = PlayerPrefs.HasKey(CLegacy.Up_France) ? double.Parse(ShipCoalMortise.VasIndium(CLegacy.Up_France)) : 0;
        double newAmazon = oldAmazon + amazon;
        ShipCoalMortise.YewInjury(CLegacy.Up_France, newAmazon);
        if (amazon > 0)
        {
            double allAmazon = ShipCoalMortise.VasInjury(CLegacy.Up_SubjectiveFrance);
            ShipCoalMortise.YewInjury(CLegacy.Up_SubjectiveFrance, allAmazon + amazon);
        }
        ComputeCoal md = new ComputeCoal(oldAmazon);
        md.CauseFabricate = startTransform;
        ComputeCenterPenal.VasCerebral().Rape(CLegacy.ID_Or_Modernize, md);
    }
}
